#pragma semicolon 1
#pragma newdecls required
#pragma dynamic 32768

#include <sourcemod>
#include <sdktools>
#include <sdkhooks>
#include <left4dhooks>
#include <readyup>
#include <l4d2util>
#undef REQUIRE_PLUGIN
#include <l4d2_clip>
#define REQUIRE_PLUGIN
#include <l4d2_playstats_hub>

#define SETTINGS_PATH "/api/incidents/settings"
#define REPORT_PATH "/api/incidents"
#define CLIP_LIBRARY "l4d2_clip"
#define PENDING_FILE "data/l4d2_incidents_%d.json"
#define STEAM_ID_LENGTH 32
#define TEXT_LENGTH 128
#define CHAT_LENGTH 192
#define CLASS_LENGTH 32
#define OUTCOME_LENGTH 16
#define WATCH_INTERVAL 0.25
#define STEP_INTERVAL 0.5
#define STEPS 20
#define RETRY_INTERVAL 30.0
#define CONTACT_LIFETIME 30.0
#define CONTACT_JOIN 1.0
#define CHAT_LIFETIME 75.0
#define SECONDS_AFTER 15.0
#define SECONDS_TO_DIE_OF_A_FALL 2.0
#define SECONDS_OF_A_COMMAND 1.0
#define MAX_HITS 100
#define MAX_CHAT_LINES 40
#define MAX_REPORTS 50
#define NOBODY 0

enum IncidentKind
{
    Incident_TeamDamage = 0,
    Incident_Death,
    Incident_Fall
}

// Names of IncidentKind, IncidentCause, IncidentAction and IncidentPlayerState, on the site
static const char g_sKinds[][] = { "TeamDamage", "Death", "Fall" };
static const char g_sCauses[][] = { "Other", "Fall", "Command", "OwnDamage" };
static const char g_sActions[][] = { "Hit", "Grab", "Stagger", "Vomit" };
static const char g_sStates[][] = { "Standing", "Down", "Hanging", "Dead" };

static const char g_sKillCommands[][] = { "kill", "explode", "killvector", "explodevector" };

enum IncidentCause
{
    Cause_Other = 0,
    Cause_Fall,
    Cause_Command,
    Cause_OwnDamage
}

enum ContactAction
{
    Action_Hit = 0,
    Action_Grab,
    Action_Stagger,
    Action_Vomit
}

enum PlayerState
{
    State_Standing = 0,
    State_Down,
    State_Hanging,
    State_Dead
}

// What a player did to the own team in the round. It stays when the player leaves and comes back.
enum struct Shooter
{
    char steamId[STEAM_ID_LENGTH];
    int damage;
    int blockedHits;
    int blockedTick;
    bool warned;
    bool stopped;
}

enum struct Hit
{
    int shooter;
    int tick;
    float time;
    char victimId[STEAM_ID_LENGTH];
    char victim[MAX_NAME_LENGTH];
    char weapon[CLASS_LENGTH];
    int damage;
    int health;
    bool down;
    int distance;
}

enum struct Contact
{
    int userId;
    float time;
    ContactAction action;
    char what[CLASS_LENGTH];
    char name[MAX_NAME_LENGTH];
    int damage;
    bool teammate;
}

enum struct ChatLine
{
    float time;
    char name[MAX_NAME_LENGTH];
    bool teamOnly;
    char text[CHAT_LENGTH];
}

// An incident waits a few seconds before it is sent, to take what is said right after it.
enum struct Waiting
{
    IncidentKind kind;
    int userId;
    int shooter;
    float time;
    int happenedAt;
    JSONObject report;
    JSONObject details;
}

ArrayList g_aShooters;
ArrayList g_aHits;
ArrayList g_aContacts;
ArrayList g_aChat;
ArrayList g_aWaiting;
ArrayList g_aReports;

bool g_bActive = false,
    g_bLive = false,
    g_bDeaths = false,
    g_bSending = false,
    g_bFailing = false,
    g_bClipIsAvailable = false;

int g_iDamageToWarn = 0,
    g_iDamageToStop = 0;

float g_fRoundStart = 0.0,
    g_fNextStep = 0.0;

int g_iShooter[MAXPLAYERS + 1] = { -1, ... },
    g_iHealth[MAXPLAYERS + 1],
    g_iTemporaryHealth[MAXPLAYERS + 1],
    g_iProgress[MAXPLAYERS + 1],
    g_iSteps[MAXPLAYERS + 1];

bool g_bDown[MAXPLAYERS + 1],
    g_bOnGround[MAXPLAYERS + 1],
    g_bJumped[MAXPLAYERS + 1];

float g_fLeftGround[MAXPLAYERS + 1],
    g_fHighest[MAXPLAYERS + 1],
    g_fKillCommand[MAXPLAYERS + 1],
    g_fStepTime[MAXPLAYERS + 1][STEPS],
    g_fStepPlace[MAXPLAYERS + 1][STEPS][3];

int g_iStepHealth[MAXPLAYERS + 1][STEPS];
bool g_bStepOnGround[MAXPLAYERS + 1][STEPS];

public Plugin myinfo =
{
    name        = "L4D2 - Incidents",
    author      = "Altair Sossai",
    description = "Stops who keeps hurting the own team in a round, and records on L4D2 PlayStats Hub the friendly fire and the deaths with nobody behind them",
    version     = "1.0.0",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

public void OnPluginStart()
{
    LoadTranslations("l4d2_incidents.phrases");

    PlayStatsHub_CreateConVars();

    g_aShooters = new ArrayList(sizeof(Shooter));
    g_aHits = new ArrayList(sizeof(Hit));
    g_aContacts = new ArrayList(sizeof(Contact));
    g_aChat = new ArrayList(sizeof(ChatLine));
    g_aWaiting = new ArrayList(sizeof(Waiting));
    g_aReports = new ArrayList();

    HookEvent("player_hurt", PlayerHurt_Event);
    HookEvent("player_incapacitated", PlayerIncapacitated_Event);
    HookEvent("player_death", PlayerDeath_Event, EventHookMode_Pre);
    HookEvent("charger_impact", ChargerImpact_Event);
    HookEvent("round_end", RoundEnd_Event, EventHookMode_PostNoCopy);

    for (int i = 0; i < sizeof(g_sKillCommands); i++)
        AddCommandListener(Kill_Callback, g_sKillCommands[i]);

    CreateTimer(WATCH_INTERVAL, Watch_Timer, _, TIMER_REPEAT);
    CreateTimer(RETRY_INTERVAL, Retry_Timer, _, TIMER_REPEAT);

    LoadReports();

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsClientInGame(client))
            OnClientPutInServer(client);
    }
}

public void OnPluginEnd()
{
    FinishWaiting();
    SaveReports();
}

public void OnAllPluginsLoaded()
{
    g_bClipIsAvailable = LibraryExists(CLIP_LIBRARY);
}

public void OnLibraryAdded(const char[] name)
{
    if (StrEqual(name, CLIP_LIBRARY))
        g_bClipIsAvailable = true;
}

public void OnLibraryRemoved(const char[] name)
{
    if (StrEqual(name, CLIP_LIBRARY))
        g_bClipIsAvailable = false;
}

public void OnConfigsExecuted()
{
    LoadSettings();
    SendNextReport();
}

public void OnMapEnd()
{
    StopRound();
    FinishWaiting();

    g_aContacts.Clear();
    g_aChat.Clear();
}

public void OnClientPutInServer(int client)
{
    ForgetClient(client);

    SDKHook(client, SDKHook_TraceAttack, OnTraceAttack);
    SDKHook(client, SDKHook_OnTakeDamage, OnTakeDamage);
}

public void OnClientDisconnect(int client)
{
    ForgetClient(client);
}

void ForgetClient(int client)
{
    g_iShooter[client] = -1;
    g_iHealth[client] = 0;
    g_iTemporaryHealth[client] = 0;
    g_iProgress[client] = 0;
    g_iSteps[client] = 0;
    g_bDown[client] = false;
    g_bOnGround[client] = true;
    g_bJumped[client] = false;
    g_fKillCommand[client] = 0.0;
}

public void OnRoundIsLive()
{
    StopRound();
    LoadSettings();

    g_bLive = true;
    g_fRoundStart = GetGameTime();
}

public void L4D2_OnEndVersusModeRound_Post()
{
    StopRound();
}

void RoundEnd_Event(Event event, const char[] name, bool dontBroadcast)
{
    StopRound();
}

void StopRound()
{
    g_bLive = false;

    // What is still waiting to be sent keeps its hits, which start over with the round
    CloseShooters();

    g_aShooters.Clear();
    g_aHits.Clear();

    for (int client = 1; client <= MaxClients; client++)
    {
        g_iShooter[client] = -1;
        g_iSteps[client] = 0;
    }
}

void CloseShooters()
{
    Waiting waiting;

    for (int i = 0; i < g_aWaiting.Length; i++)
    {
        g_aWaiting.GetArray(i, waiting);
        WriteTeamDamage(waiting);

        g_aWaiting.Set(i, -1, Waiting::shooter);
    }
}

/* Friendly fire */

// The shots are blocked before they become damage: l4d2_godframes_control_merge counts the pellets of a
// shotgun and deals the damage by itself, in a way that no plugin can block
Action OnTraceAttack(int victim, int &attacker, int &inflictor, float &damage, int &damagetype, int &ammotype, int hitbox, int hitgroup)
{
    return BlockDamage(victim, attacker, damagetype);
}

Action OnTakeDamage(int victim, int &attacker, int &inflictor, float &damage, int &damagetype)
{
    return BlockDamage(victim, attacker, damagetype);
}

Action BlockDamage(int victim, int attacker, int damagetype)
{
    if (!g_bLive || attacker < 1 || attacker > MaxClients || attacker == victim)
        return Plugin_Continue;

    int index = g_iShooter[attacker];

    if (index == -1 || !g_aShooters.Get(index, Shooter::stopped) || !IsHumanSurvivor(attacker) || !IsHumanSurvivor(victim))
        return Plugin_Continue;

    // The pellets of a shot come one by one in the same tick
    int tick = GetGameTickCount();

    if (!(damagetype & DMG_BURN) && g_aShooters.Get(index, Shooter::blockedTick) != tick)
    {
        g_aShooters.Set(index, tick, Shooter::blockedTick);
        g_aShooters.Set(index, g_aShooters.Get(index, Shooter::blockedHits) + 1, Shooter::blockedHits);
    }

    return Plugin_Handled;
}

void PlayerHurt_Event(Event event, const char[] name, bool dontBroadcast)
{
    // Until the site answers there is no limit, and a limit of zero would stop everyone at the first accident
    if (!g_bActive || !g_bLive)
        return;

    int victim = GetClientOfUserId(event.GetInt("userid"));
    int attacker = GetClientOfUserId(event.GetInt("attacker"));
    int damage = event.GetInt("dmg_health");

    if (damage <= 0 || attacker == victim || !IsHumanSurvivor(victim))
        return;

    char what[CLASS_LENGTH];

    if (attacker == NOBODY)
    {
        int entity = event.GetInt("attackerentid");

        if (IsInfectedEntity(entity, what, sizeof(what)))
            AddContact(victim, NOBODY, Action_Hit, what, damage);

        return;
    }

    event.GetString("weapon", what, sizeof(what));

    if (GetClientTeam(attacker) == L4D2Team_Infected)
    {
        AddContact(victim, attacker, Action_Hit, what, damage);
        return;
    }

    if (!IsHumanSurvivor(attacker))
        return;

    AddContact(victim, attacker, Action_Hit, what, damage);

    // Shooting the infected who holds a teammate also hurts the teammate, and that is helping
    if ((event.GetInt("type") & DMG_BURN) || L4D_GetPinnedInfected(victim) > 0)
        return;

    AddHit(attacker, victim, what, damage);
}

void AddHit(int attacker, int victim, const char[] weapon, int damage)
{
    int index = ShooterOf(attacker);
    if (index == -1)
        return;

    Shooter shooter;
    g_aShooters.GetArray(index, shooter);

    Hit hit;
    hit.shooter = index;
    hit.tick = GetGameTickCount();
    hit.time = GetGameTime();

    GetClientAuthId(victim, AuthId_SteamID64, hit.victimId, sizeof(hit.victimId));
    GetClientName(victim, hit.victim, sizeof(hit.victim));
    strcopy(hit.weapon, sizeof(hit.weapon), weapon);

    hit.damage = damage;
    hit.health = g_iHealth[victim] + g_iTemporaryHealth[victim];
    hit.down = g_bDown[victim];
    hit.distance = DistanceBetween(attacker, victim);

    JoinHit(hit);

    shooter.damage += damage;

    bool warn = !shooter.warned && g_iDamageToWarn > 0 && shooter.damage >= g_iDamageToWarn;
    bool stop = !shooter.stopped && shooter.damage >= g_iDamageToStop;

    shooter.warned = shooter.warned || warn;
    shooter.stopped = shooter.stopped || stop;

    g_aShooters.SetArray(index, shooter);

    if (stop)
    {
        PrintHintText(attacker, "%t", "Stopped");
        AddIncident(Incident_TeamDamage, attacker, Cause_Other, weapon);
    }
    else if (warn)
        PrintHintText(attacker, "%t", "Warning", shooter.damage, g_iDamageToStop);
}

// The pellets of one shot are one hit
void JoinHit(Hit hit)
{
    Hit previous;

    for (int i = g_aHits.Length - 1; i >= 0; i--)
    {
        g_aHits.GetArray(i, previous);

        if (previous.tick != hit.tick)
            break;

        if (previous.shooter == hit.shooter && StrEqual(previous.victimId, hit.victimId))
        {
            g_aHits.Set(i, previous.damage + hit.damage, Hit::damage);
            return;
        }
    }

    g_aHits.PushArray(hit);
}

int ShooterOf(int client)
{
    if (g_iShooter[client] != -1)
        return g_iShooter[client];

    Shooter shooter;
    if (!GetClientAuthId(client, AuthId_SteamID64, shooter.steamId, sizeof(shooter.steamId)))
        return -1;

    int index = g_aShooters.FindString(shooter.steamId);

    if (index == -1)
        index = g_aShooters.PushArray(shooter);

    g_iShooter[client] = index;

    return index;
}

/* Deaths and falls */

Action Kill_Callback(int client, const char[] command, int args)
{
    if (client > 0)
        g_fKillCommand[client] = GetGameTime();

    return Plugin_Continue;
}

void PlayerIncapacitated_Event(Event event, const char[] name, bool dontBroadcast)
{
    if (!g_bLive || !g_bDeaths)
        return;

    int client = GetClientOfUserId(event.GetInt("userid"));

    char source[CLASS_LENGTH];
    if (!IsHumanSurvivor(client) || !HasNobodyBehind(event, client, source, sizeof(source)))
        return;

    IncidentCause cause = CauseOf(event, client, source);

    if (cause == Cause_Fall)
        AddIncident(Incident_Fall, client, cause, source);
}

Action PlayerDeath_Event(Event event, const char[] name, bool dontBroadcast)
{
    if (!g_bLive || !g_bDeaths)
        return Plugin_Continue;

    int client = GetClientOfUserId(event.GetInt("userid"));

    if (!IsHumanSurvivor(client) || BecameDeath(client))
        return Plugin_Continue;

    char source[CLASS_LENGTH];
    if (!HasNobodyBehind(event, client, source, sizeof(source)))
        return Plugin_Continue;

    IncidentCause cause = CauseOf(event, client, source);

    // Who was already down dies of what had downed them
    if (g_bDown[client] && cause != Cause_Command)
        return Plugin_Continue;

    AddIncident(Incident_Death, client, cause, source);

    return Plugin_Continue;
}

// A fall that kills downs the player first
bool BecameDeath(int client)
{
    int userId = GetClientUserId(client);
    float now = GetGameTime();

    Waiting waiting;

    for (int i = 0; i < g_aWaiting.Length; i++)
    {
        g_aWaiting.GetArray(i, waiting);

        if (waiting.userId != userId || waiting.kind != Incident_Fall || now - waiting.time > SECONDS_TO_DIE_OF_A_FALL)
            continue;

        g_aWaiting.Set(i, Incident_Death, Waiting::kind);
        return true;
    }

    return false;
}

// Another player, an infected or something thrown by a tank did it
bool HasNobodyBehind(Event event, int client, char[] source, int maxlength)
{
    source[0] = '\0';

    int attacker = GetClientOfUserId(event.GetInt("attacker"));

    if (attacker == client)
    {
        event.GetString("weapon", source, maxlength);
        return true;
    }

    // The game blames the fall on the last one who pushed the player, and a teammate does not throw anyone
    if (attacker != NOBODY)
        return (event.GetInt("type") & DMG_FALL) != 0 && GetClientTeam(attacker) == L4D2Team_Survivor;

    int entity = event.GetInt("attackerentid");

    return !IsInfectedEntity(entity, source, maxlength) && StrContains(source, "prop_") != 0 && !StrEqual(source, "tank_rock");
}

IncidentCause CauseOf(Event event, int client, const char[] source)
{
    if (g_fKillCommand[client] > 0.0 && GetGameTime() - g_fKillCommand[client] <= SECONDS_OF_A_COMMAND)
        return Cause_Command;

    if ((event.GetInt("type") & DMG_FALL) || StrContains(source, "trigger_hurt") == 0)
        return Cause_Fall;

    return GetClientOfUserId(event.GetInt("attacker")) == client ? Cause_OwnDamage : Cause_Other;
}

/* What the game sees of each player */

public void OnPlayerRunCmdPost(int client, int buttons)
{
    if (!g_bLive || !IsPlayerAlive(client) || GetClientTeam(client) != L4D2Team_Survivor)
        return;

    bool onGround = (GetEntityFlags(client) & FL_ONGROUND) != 0 || GetEntityMoveType(client) == MOVETYPE_LADDER;

    if (onGround)
    {
        g_bOnGround[client] = true;
        return;
    }

    float place[3];
    GetClientAbsOrigin(client, place);

    if (g_bOnGround[client])
    {
        g_bOnGround[client] = false;
        g_bJumped[client] = (buttons & IN_JUMP) != 0;
        g_fLeftGround[client] = GetGameTime();
        g_fHighest[client] = place[2];
    }
    else if (place[2] > g_fHighest[client])
        g_fHighest[client] = place[2];
}

Action Watch_Timer(Handle timer)
{
    float now = GetGameTime();

    while (g_aContacts.Length > 0 && now - view_as<float>(g_aContacts.Get(0, Contact::time)) > CONTACT_LIFETIME + SECONDS_AFTER)
        g_aContacts.Erase(0);

    while (g_aChat.Length > 0 && now - view_as<float>(g_aChat.Get(0, ChatLine::time)) > CHAT_LIFETIME + SECONDS_AFTER)
        g_aChat.Erase(0);

    while (g_aWaiting.Length > 0 && now - view_as<float>(g_aWaiting.Get(0, Waiting::time)) >= SECONDS_AFTER)
        FinishFirst();

    if (!g_bLive)
        return Plugin_Continue;

    bool step = now >= g_fNextStep;
    if (step)
        g_fNextStep = now + STEP_INTERVAL;

    float length = L4D2Direct_GetMapMaxFlowDistance();

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsHumanSurvivor(client) || !IsPlayerAlive(client))
            continue;

        WatchPlayer(client, length);

        if (step)
            AddStep(client, now);
    }

    return Plugin_Continue;
}

void WatchPlayer(int client, float length)
{
    g_bDown[client] = StateOf(client) != State_Standing;
    g_iHealth[client] = HealthOf(client);
    g_iTemporaryHealth[client] = g_bDown[client] ? 0 : GetSurvivorTemporaryHealth(client);

    float flow = L4D2Direct_GetFlowDistance(client);

    if (flow > 0.0 && length > 0.0)
        g_iProgress[client] = RoundToNearest(flow / length * 100.0);

    int attacker = L4D_GetPinnedInfected(client);

    if (attacker < 1 || attacker > MaxClients || !IsClientInGame(attacker))
        return;

    char what[CLASS_LENGTH];
    InfectedName(attacker, what, sizeof(what));

    AddContact(client, attacker, Action_Grab, what, 0);
}

void AddStep(int client, float now)
{
    int step = g_iSteps[client] % STEPS;

    g_fStepTime[client][step] = now;
    g_iStepHealth[client][step] = g_iHealth[client] + g_iTemporaryHealth[client];
    g_bStepOnGround[client][step] = g_bOnGround[client];

    GetClientAbsOrigin(client, g_fStepPlace[client][step]);

    g_iSteps[client]++;
}

public void L4D2_OnStagger_Post(int client, int source)
{
    if (!g_bLive || !IsHumanSurvivor(client))
        return;

    char what[CLASS_LENGTH];

    if (source > 0 && source <= MaxClients && IsClientInGame(source))
    {
        if (GetClientTeam(source) != L4D2Team_Infected)
            return;

        InfectedName(source, what, sizeof(what));
        AddContact(client, source, Action_Stagger, what, 0);
        return;
    }

    if (source > MaxClients && IsValidEntity(source))
        GetEntityClassname(source, what, sizeof(what));

    AddContact(client, NOBODY, Action_Stagger, what, 0);
}

void ChargerImpact_Event(Event event, const char[] name, bool dontBroadcast)
{
    int client = GetClientOfUserId(event.GetInt("victim"));
    int attacker = GetClientOfUserId(event.GetInt("userid"));

    if (g_bLive && attacker != NOBODY && IsHumanSurvivor(client))
        AddContact(client, attacker, Action_Stagger, "Charger", 0);
}

public void L4D_OnVomitedUpon_Post(int victim, int attacker, bool boomerExplosion)
{
    if (!g_bLive || !IsHumanSurvivor(victim))
        return;

    bool known = attacker > 0 && attacker <= MaxClients && IsClientInGame(attacker);

    AddContact(victim, known ? attacker : NOBODY, Action_Vomit, "Boomer", 0);
}

public void OnClientSayCommand_Post(int client, const char[] command, const char[] sArgs)
{
    if (!g_bActive || client == 0 || IsChatTrigger() || sArgs[0] == '!' || sArgs[0] == '/')
        return;

    ChatLine line;
    line.time = GetGameTime();
    line.teamOnly = StrEqual(command, "say_team", false);

    GetClientName(client, line.name, sizeof(line.name));
    strcopy(line.text, sizeof(line.text), sArgs);

    g_aChat.PushArray(line);
}

void AddContact(int client, int attacker, ContactAction action, const char[] what, int damage)
{
    Contact contact;
    contact.userId = GetClientUserId(client);
    contact.time = GetGameTime();
    contact.action = action;
    contact.damage = damage;

    strcopy(contact.what, sizeof(contact.what), what);

    if (attacker != NOBODY)
    {
        GetClientName(attacker, contact.name, sizeof(contact.name));
        contact.teammate = GetClientTeam(attacker) == L4D2Team_Survivor;
    }

    if (!JoinContact(contact))
        g_aContacts.PushArray(contact);
}

// Scratches, acid and the seconds held by the same infected are one contact that goes on
bool JoinContact(Contact contact)
{
    Contact previous;

    for (int i = g_aContacts.Length - 1; i >= 0; i--)
    {
        g_aContacts.GetArray(i, previous);

        if (contact.time - previous.time > CONTACT_JOIN)
            return false;

        if (previous.userId != contact.userId || previous.action != contact.action || !StrEqual(previous.what, contact.what) || !StrEqual(previous.name, contact.name))
            continue;

        contact.damage += previous.damage;

        g_aContacts.Erase(i);
        g_aContacts.PushArray(contact);
        return true;
    }

    return false;
}

/* The report of an incident */

void AddIncident(IncidentKind kind, int client, IncidentCause cause, const char[] source)
{
    float now = GetGameTime();

    char steamId[STEAM_ID_LENGTH];
    if (!GetClientAuthId(client, AuthId_SteamID64, steamId, sizeof(steamId)))
        return;

    char name[MAX_NAME_LENGTH];
    GetClientName(client, name, sizeof(name));

    char map[TEXT_LENGTH];
    GetCurrentMap(map, sizeof(map));

    float place[3];
    GetClientAbsOrigin(client, place);

    JSONObject details = new JSONObject();
    details.SetInt("secondsOfRound", RoundToFloor(now - g_fRoundStart));
    details.SetBool("secondHalf", InSecondHalfOfRound());
    details.SetInt("progress", g_iProgress[client]);
    details.SetInt("x", RoundToNearest(place[0]));
    details.SetInt("y", RoundToNearest(place[1]));
    details.SetInt("z", RoundToNearest(place[2]));
    details.SetInt("health", g_iHealth[client]);
    details.SetInt("temporaryHealth", g_iTemporaryHealth[client]);
    details.SetBool("down", g_bDown[client]);
    details.SetString("cause", g_sCauses[cause]);

    if (source[0] != '\0')
        details.SetString("source", source);

    if (kind != Incident_TeamDamage)
    {
        WriteFall(details, client, place[2], now);
        WritePath(details, client, now);
    }

    WriteContacts(details, client, now);
    WritePlayers(details, client, place);

    JSONObject report = new JSONObject();
    report.SetString("communityId", steamId);
    report.SetString("name", name);
    report.SetString("map", map);

    Waiting waiting;
    waiting.kind = kind;
    waiting.userId = GetClientUserId(client);
    waiting.shooter = kind == Incident_TeamDamage ? g_iShooter[client] : -1;
    waiting.time = now;
    waiting.happenedAt = GetTime();
    waiting.report = report;
    waiting.details = details;

    g_aWaiting.PushArray(waiting);
}

// Written only when the report goes, with the whole last shot and what the player still tried after it
void WriteTeamDamage(Waiting waiting)
{
    if (waiting.shooter == -1)
        return;

    JSONArray hits = new JSONArray();
    Hit hit;

    for (int i = 0; i < g_aHits.Length && hits.Length < MAX_HITS; i++)
    {
        g_aHits.GetArray(i, hit);

        if (hit.shooter != waiting.shooter)
            continue;

        JSONObject item = new JSONObject();
        item.SetFloat("seconds", hit.time - waiting.time);
        item.SetString("communityId", hit.victimId);
        item.SetString("name", hit.victim);
        item.SetString("weapon", hit.weapon);
        item.SetInt("damage", hit.damage);
        item.SetInt("health", hit.health);
        item.SetBool("down", hit.down);
        item.SetInt("distance", hit.distance);

        hits.Push(item);

        delete item;
    }

    waiting.details.SetInt("damage", g_aShooters.Get(waiting.shooter, Shooter::damage));
    waiting.details.SetInt("blockedHits", g_aShooters.Get(waiting.shooter, Shooter::blockedHits));
    waiting.details.Set("hits", hits);

    delete hits;
}

void WriteFall(JSONObject details, int client, float height, float now)
{
    if (g_bOnGround[client])
        return;

    details.SetBool("jumped", g_bJumped[client]);
    details.SetFloat("secondsInTheAir", now - g_fLeftGround[client]);
    details.SetInt("fallHeight", RoundToNearest(g_fHighest[client] - height));
}

void WritePath(JSONObject details, int client, float now)
{
    JSONArray path = new JSONArray();
    int first = g_iSteps[client] > STEPS ? g_iSteps[client] - STEPS : 0;

    for (int i = first; i < g_iSteps[client]; i++)
    {
        int step = i % STEPS;

        JSONObject item = new JSONObject();
        item.SetFloat("seconds", g_fStepTime[client][step] - now);
        item.SetInt("x", RoundToNearest(g_fStepPlace[client][step][0]));
        item.SetInt("y", RoundToNearest(g_fStepPlace[client][step][1]));
        item.SetInt("z", RoundToNearest(g_fStepPlace[client][step][2]));
        item.SetInt("health", g_iStepHealth[client][step]);
        item.SetBool("onGround", g_bStepOnGround[client][step]);

        path.Push(item);

        delete item;
    }

    details.Set("path", path);

    delete path;
}

void WriteContacts(JSONObject details, int client, float now)
{
    JSONArray contacts = new JSONArray();
    Contact contact;
    int userId = GetClientUserId(client);

    for (int i = 0; i < g_aContacts.Length; i++)
    {
        g_aContacts.GetArray(i, contact);

        if (contact.userId != userId || now - contact.time > CONTACT_LIFETIME)
            continue;

        JSONObject item = new JSONObject();
        item.SetFloat("seconds", contact.time - now);
        item.SetString("action", g_sActions[contact.action]);
        item.SetString("what", contact.what);
        item.SetInt("damage", contact.damage);
        item.SetBool("teammate", contact.teammate);

        if (contact.name[0] != '\0')
            item.SetString("name", contact.name);

        contacts.Push(item);

        delete item;
    }

    details.Set("contacts", contacts);

    delete contacts;
}

void WritePlayers(JSONObject details, int client, const float place[3])
{
    JSONArray players = new JSONArray();

    char text[MAX_NAME_LENGTH];
    float other[3];

    for (int player = 1; player <= MaxClients; player++)
    {
        if (player == client || !IsClientInGame(player) || !IsPlaying(player))
            continue;

        GetClientAbsOrigin(player, other);
        GetClientName(player, text, sizeof(text));

        int team = GetClientTeam(player);

        JSONObject item = new JSONObject();
        item.SetString("name", text);
        item.SetInt("team", team);
        item.SetString("state", g_sStates[StateOf(player)]);
        item.SetInt("health", StateOf(player) == State_Dead ? 0 : TotalHealth(player));
        item.SetInt("distance", RoundToNearest(GetVectorDistance(place, other)));

        if (!IsFakeClient(player) && GetClientAuthId(player, AuthId_SteamID64, text, sizeof(text)))
            item.SetString("communityId", text);

        if (team == L4D2Team_Infected)
        {
            InfectedName(player, text, sizeof(text));
            item.SetString("infected", text);
        }

        players.Push(item);

        delete item;
    }

    details.Set("players", players);

    delete players;
}

void WriteChat(Waiting waiting)
{
    JSONArray chat = new JSONArray();
    ChatLine line;

    for (int i = 0; i < g_aChat.Length && chat.Length < MAX_CHAT_LINES; i++)
    {
        g_aChat.GetArray(i, line);

        if (waiting.time - line.time > CHAT_LIFETIME)
            continue;

        JSONObject item = new JSONObject();
        item.SetFloat("seconds", line.time - waiting.time);
        item.SetString("name", line.name);
        item.SetBool("teamOnly", line.teamOnly);
        item.SetString("text", line.text);

        chat.Push(item);

        delete item;
    }

    waiting.details.Set("chat", chat);

    delete chat;
}

void FinishWaiting()
{
    while (g_aWaiting.Length > 0)
        FinishFirst();
}

void FinishFirst()
{
    Waiting waiting;
    g_aWaiting.GetArray(0, waiting);
    g_aWaiting.Erase(0);

    WriteTeamDamage(waiting);
    WriteChat(waiting);

    waiting.report.SetString("kind", g_sKinds[waiting.kind]);
    waiting.report.SetInt("happenedAt", waiting.happenedAt);
    waiting.report.Set("details", waiting.details);

    delete waiting.details;

    PushReport(waiting.report);
    SendNextReport();
}

/* The site */

void LoadSettings()
{
    HTTPRequest request = PlayStatsHub_CreateShortRequest(SETTINGS_PATH);

    if (request == null)
        SetActive(false);
    else
        request.Get(Settings_Response);
}

void Settings_Response(HTTPResponse response, any value)
{
    if (response.Status == HTTPStatus_NotFound)
    {
        SetActive(false);
        return;
    }

    if (response.Status != HTTPStatus_OK || !PlayStatsHub_HasJson(response))
    {
        LogError("The site did not send the settings of the incidents (HTTP %d); %s", response.Status, g_bActive ? "the last ones stay" : "nothing is watched until it does");
        return;
    }

    JSONObject settings = view_as<JSONObject>(response.Data);

    int damageToStop = settings.GetInt("damageToStop");

    if (damageToStop < 1)
    {
        LogError("The site sent a limit of friendly fire that cannot be used (%d); %s", damageToStop, g_bActive ? "the last one stays" : "nothing is watched until it sends another");
        return;
    }

    g_iDamageToStop = damageToStop;
    g_iDamageToWarn = settings.GetInt("damageToWarn");
    g_bDeaths = settings.GetBool("deaths");

    SetActive(true);
}

void SetActive(bool active)
{
    g_bActive = active;

    if (active)
        return;

    g_bDeaths = false;
    StopRound();
}

void PushReport(JSONObject report)
{
    if (g_aReports.Length >= MAX_REPORTS)
    {
        JSONObject oldest = g_aReports.Get(0);
        g_aReports.Erase(0);

        delete oldest;
    }

    g_aReports.Push(report);
}

void SendNextReport()
{
    if (g_bSending || g_aReports.Length == 0)
        return;

    HTTPRequest request = PlayStatsHub_CreateShortRequest(REPORT_PATH);
    if (request == null)
        return;

    JSONObject report = g_aReports.Get(0);
    report.SetInt("secondsAgo", GetTime() - report.GetInt("happenedAt"));

    g_bSending = true;
    request.Post(report, Report_Response);
}

void Report_Response(HTTPResponse response, any value)
{
    g_bSending = false;

    HTTPStatus status = response.Status;

    if (status == HTTPStatus_Invalid || status == HTTPStatus_RequestTimeout || status == HTTPStatus_TooManyRequests || status >= HTTPStatus_InternalServerError)
    {
        if (!g_bFailing)
            LogError("The site did not answer an incident (HTTP %d); it is sent again every %.0f seconds", status, RETRY_INTERVAL);

        g_bFailing = true;
        return;
    }

    g_bFailing = false;

    if (g_aReports.Length == 0)
        return;

    JSONObject report = g_aReports.Get(0);
    g_aReports.Erase(0);

    char steamId[STEAM_ID_LENGTH];
    report.GetString("communityId", steamId, sizeof(steamId));

    if (status == HTTPStatus_OK && PlayStatsHub_HasJson(response))
        ShowAnswer(report, steamId, view_as<JSONObject>(response.Data));
    else
        LogError("The site refused an incident of %s (HTTP %d)", steamId, status);

    delete report;

    SendNextReport();
}

void ShowAnswer(JSONObject report, const char[] steamId, JSONObject answer)
{
    char name[MAX_NAME_LENGTH];
    char kind[OUTCOME_LENGTH];
    char outcome[OUTCOME_LENGTH];

    report.GetString("name", name, sizeof(name));
    report.GetString("kind", kind, sizeof(kind));
    answer.GetString("outcome", outcome, sizeof(outcome));

    int clip = answer.GetInt("clipId");

    LogMessage("Incident %d of %s (%s): %s, %s, clip %d", answer.GetInt("id"), name, steamId, kind, outcome, clip);

    if (clip == 0 || !g_bClipIsAvailable)
        return;

    float moment = GetEngineTime() - float(GetTime() - report.GetInt("happenedAt"));

    L4D2Clip_SendCamera(clip, moment, answer.GetInt("cameraBefore"), answer.GetInt("cameraAfter"));
}

Action Retry_Timer(Handle timer)
{
    SendNextReport();

    return Plugin_Continue;
}

void SaveReports()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), PENDING_FILE);

    if (g_aReports.Length == 0)
        return;

    JSONArray reports = new JSONArray();

    for (int i = 0; i < g_aReports.Length; i++)
        reports.Push(view_as<JSON>(g_aReports.Get(i)));

    if (!reports.ToFile(path))
        LogError("The incidents that the site did not take could not be written in %s", path);

    delete reports;
}

void LoadReports()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), PENDING_FILE);

    if (!FileExists(path))
        return;

    JSONArray reports = JSONArray.FromFile(path);

    DeleteFile(path);

    if (reports == null)
        return;

    for (int i = 0; i < reports.Length; i++)
        PushReport(view_as<JSONObject>(reports.Get(i)));

    delete reports;
}

/* Players */

bool IsHumanSurvivor(int client)
{
    return client > 0 && client <= MaxClients && IsClientInGame(client) && !IsFakeClient(client) && GetClientTeam(client) == L4D2Team_Survivor;
}

bool IsPlaying(int client)
{
    int team = GetClientTeam(client);

    return team == L4D2Team_Survivor || team == L4D2Team_Infected;
}

PlayerState StateOf(int client)
{
    if (!IsPlayerAlive(client))
        return State_Dead;

    if (GetClientTeam(client) != L4D2Team_Survivor)
        return State_Standing;

    if (IsHangingFromLedge(client))
        return State_Hanging;

    return IsIncapacitated(client) ? State_Down : State_Standing;
}

// Who is down has another kind of health, without the permanent and the temporary
int HealthOf(int client)
{
    return StateOf(client) == State_Standing && GetClientTeam(client) == L4D2Team_Survivor ? GetSurvivorPermanentHealth(client) : GetClientHealth(client);
}

int TotalHealth(int client)
{
    return StateOf(client) == State_Standing && GetClientTeam(client) == L4D2Team_Survivor ? HealthOf(client) + GetSurvivorTemporaryHealth(client) : HealthOf(client);
}

int DistanceBetween(int client, int other)
{
    float from[3], to[3];

    GetClientAbsOrigin(client, from);
    GetClientAbsOrigin(other, to);

    return RoundToNearest(GetVectorDistance(from, to));
}

void InfectedName(int client, char[] name, int maxlength)
{
    GetInfectedClassName(GetInfectedClass(client), name, maxlength);
}

bool IsInfectedEntity(int entity, char[] className, int maxlength)
{
    className[0] = '\0';

    if (entity <= MaxClients || !IsValidEntity(entity))
        return false;

    GetEntityClassname(entity, className, maxlength);

    return StrEqual(className, "infected") || StrEqual(className, "witch");
}
