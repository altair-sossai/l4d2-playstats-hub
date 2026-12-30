#pragma semicolon 1
#pragma newdecls required
#pragma dynamic 16384

#include <sourcemod>
#include <left4dhooks>
#include <readyup>
#undef REQUIRE_PLUGIN
#include <lerpmonitor>
#include <l4d2_broadcast_accounts>
#include <l4d2_afk_to_spec>
#define REQUIRE_PLUGIN
#include <colors>
#include <l4d2_playstats_hub>

#define QUEUE_CONNECTIONS_PATH "/api/queue/connections"
#define QUEUE_DISCONNECTIONS_PATH "/api/queue/disconnections"
#define QUEUE_PLAYERS_PATH "/api/queue/players"
#define QUEUE_TEAMS_PATH "/api/queue/teams"
#define QUEUE_WINNER_PATH "/api/queue/winner"
#define QUEUE_REORGANIZE_PATH "/api/queue/reorganize"
#define STATUS_COMMAND "sm_shared_queue_status"
#define LERPMONITOR_LIBRARY "lerpmonitor"
#define BROADCAST_ACCOUNTS_LIBRARY "l4d2_broadcast_accounts"
#define AFK_LIBRARY "l4d2_afk_to_spec"
#define CHAMPIONSHIP_GAME_CVAR "l4d2_championship_game"
#define MAX_QUEUE_MESSAGE_LENGTH 120
#define STEAM_ID_LENGTH 64
#define PATH_LENGTH 64
#define PENDING_MAX 256
#define RETRY_INTERVAL 10.0
#define FIX_TEAMS_DURATION 60.0
#define FILL_AFK_SLOT_DELAY 0.5
#define JOINED_TEAM_DELAY 1.0
#define NO_WINNER -1

#define SLOT_TAG "{orange}[%t] {default}%t", "Slot"
#define QUEUE_TAG "{orange}%t {default}%s", "Queue"

enum HubCall
{
    HubCall_Load = 0,
    HubCall_Event,
    HubCall_Sync
}

enum HubMethod
{
    HubMethod_Post = 0,
    HubMethod_Put
}

ConVar g_cvDisconnectTimeout,
       g_cvEndMapDelay,
       g_cvMaxClaims,
       g_cvSyncInterval,
       g_cvFillAfkSlot,
       g_cvMinLerp,
       g_cvMaxLerp;

ArrayList g_aQueue,
          g_aTeamA,
          g_aTeamB;

ArrayList g_hPendingPaths,
          g_hPendingMethods,
          g_hPendingCalls,
          g_hPendingBodies;

Handle g_hSyncTimer = null;

int g_iClaims[MAXPLAYERS + 1][MAXPLAYERS + 1];

bool g_bChoseSpectators[MAXPLAYERS + 1];

int g_iWinningTeam = NO_WINNER;

bool g_bLerpMonitorIsAvailable = false,
     g_bBroadcastAccountsIsAvailable = false,
     g_bAfkIsAvailable = false,
     g_bFixingTeams = false,
     g_bQueueShown = false,
     g_bMixInProgress = false,
     g_bChampionshipGame = false,
     g_bRoundOver = false,
     g_bLoaded = false,
     g_bSending = false,
     g_bRetryScheduled = false,
     g_bFailing = false,
     g_bRejected = false;

enum struct Player
{
    char steamId[STEAM_ID_LENGTH];
    int expiresAt;
}

public Plugin myinfo =
{
    name        = "L4D2 - Shared Queue",
    author      = "Altair Sossai",
    description = "Arranges players in one queue shared by the game servers of L4D2 PlayStats Hub, showing who are the next players who should play",
    version     = "1.3.0",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

public void OnPluginStart()
{
    LoadTranslations("l4d2_shared_queue.phrases");

    PlayStatsHub_CreateConVars();

    g_cvDisconnectTimeout = CreateConVar("l4d2_shared_queue_disconnect_timeout", "300", "How many seconds a disconnected player stays in the queue before being removed", FCVAR_NOTIFY, true, 0.0, true, 3600.0);
    g_cvEndMapDelay = CreateConVar("l4d2_shared_queue_endmap_delay", "8.0", "How many seconds after the map's second round ends before showing the queue to everyone (waits for the MVP/stats to be shown first)", FCVAR_NOTIFY, true, 0.0);
    g_cvMaxClaims = CreateConVar("l4d2_shared_queue_max_claims", "2", "How many times a player can claim a slot from the same player before the game goes live", FCVAR_NOTIFY, true, 0.0);
    g_cvSyncInterval = CreateConVar("l4d2_shared_queue_sync_interval", "15", "Seconds between two updates of the queue from the site, which brings the changes made by the other game servers", FCVAR_NOTIFY, true, 5.0, true, 60.0);
    g_cvFillAfkSlot = CreateConVar("l4d2_shared_queue_fill_afk_slot", "1", "Whether the next player of the queue takes the slot of a player moved to spectators for being AFK in the ready-up of a new game", FCVAR_NOTIFY, true, 0.0, true, 1.0);

    g_cvSyncInterval.AddChangeHook(SyncInterval_Changed);

    g_aQueue = new ArrayList(sizeof(Player));
    g_aTeamA = new ArrayList(ByteCountToCells(STEAM_ID_LENGTH));
    g_aTeamB = new ArrayList(ByteCountToCells(STEAM_ID_LENGTH));

    g_hPendingPaths = new ArrayList(ByteCountToCells(PATH_LENGTH));
    g_hPendingMethods = new ArrayList();
    g_hPendingCalls = new ArrayList();
    g_hPendingBodies = new ArrayList();

    HookEvent("round_start", RoundStart_Event, EventHookMode_PostNoCopy);
    HookEvent("player_team", PlayerTeam_Event, EventHookMode_Post);

    RegConsoleCmd("sm_fila", PrintQueueCmd, "Print the queue");
    RegConsoleCmd("sm_queue", PrintQueueCmd, "Print the queue");

    RegConsoleCmd("sm_vaga", RequestSlotCmd, "Request a slot in the game");
    RegConsoleCmd("sm_slot", RequestSlotCmd, "Request a slot in the game");

    RegServerCmd(STATUS_COMMAND, StatusCmd, "Prints the queue of this server, the teams of the game and the requests waiting for L4D2 PlayStats Hub");

    AddCommandListener(Spectate_Callback, "sm_spectate");
    AddCommandListener(Spectate_Callback, "sm_spec");
    AddCommandListener(Spectate_Callback, "sm_s");
    AddCommandListener(JoinTeam_Callback, "jointeam");

    CreateTimer(3.0, WinningTeam_Timer, _, TIMER_REPEAT);

    StartSyncTimer();
}

public void OnConfigsExecuted()
{
    g_cvMinLerp = FindConVar("sm_min_lerp");
    g_cvMaxLerp = FindConVar("sm_max_lerp");

    if (g_bLoaded)
        return;

    g_bLoaded = true;

    LoadQueue();
}

public void OnAllPluginsLoaded()
{
    g_bLerpMonitorIsAvailable = LibraryExists(LERPMONITOR_LIBRARY);
    g_bBroadcastAccountsIsAvailable = LibraryExists(BROADCAST_ACCOUNTS_LIBRARY);
    g_bAfkIsAvailable = LibraryExists(AFK_LIBRARY);
}

public void OnLibraryAdded(const char[] name)
{
    if (StrEqual(name, BROADCAST_ACCOUNTS_LIBRARY))
        g_bBroadcastAccountsIsAvailable = true;

    if (StrEqual(name, AFK_LIBRARY))
        g_bAfkIsAvailable = true;

    if (!StrEqual(name, LERPMONITOR_LIBRARY))
        return;

    g_bLerpMonitorIsAvailable = true;
    g_cvMinLerp = FindConVar("sm_min_lerp");
    g_cvMaxLerp = FindConVar("sm_max_lerp");
}

public void OnLibraryRemoved(const char[] name)
{
    if (StrEqual(name, LERPMONITOR_LIBRARY))
        g_bLerpMonitorIsAvailable = false;

    if (StrEqual(name, BROADCAST_ACCOUNTS_LIBRARY))
        g_bBroadcastAccountsIsAvailable = false;

    if (StrEqual(name, AFK_LIBRARY))
        g_bAfkIsAvailable = false;
}

void SyncInterval_Changed(ConVar convar, const char[] oldValue, const char[] newValue)
{
    StartSyncTimer();
}

void StartSyncTimer()
{
    delete g_hSyncTimer;

    g_hSyncTimer = CreateTimer(g_cvSyncInterval.FloatValue, Sync_Timer, _, TIMER_REPEAT);
}

void RoundStart_Event(Handle event, const char[] name, bool dontBroadcast)
{
    g_bFixingTeams = false;
    g_bQueueShown = false;
    g_bMixInProgress = false;
    g_bRoundOver = false;

    CreateTimer(2.5, EnableFixTeam_Timer);
    CreateTimer(30.0, SuggestSlotCommand_Timer);
}

public void L4D2_OnEndVersusModeRound_Post()
{
    g_bRoundOver = true;

    if (IsChampionshipGame())
        return;

    if (!GameRules_GetProp("m_bInSecondHalfOfRound"))
        return;

    if (g_bQueueShown)
        return;

    g_bQueueShown = true;
    g_iWinningTeam = GetWinningTeam();

    SendWinner();

    CreateTimer(g_cvEndMapDelay.FloatValue, ShowQueueEndMap_Timer);
}

Action ShowQueueEndMap_Timer(Handle timer)
{
    PrintQueue(0);

    return Plugin_Stop;
}

void PlayerTeam_Event(Event event, const char[] name, bool dontBroadcast)
{
    int client = GetClientOfUserId(event.GetInt("userid"));
    if (!IsPlayerClient(client))
        return;

    // Repeating !s swaps a spectator to a team and back in a moment
    if (IsSurvivorOrInfected(event.GetInt("team")))
        CreateTimer(JOINED_TEAM_DELAY, JoinedTeam_Timer, GetClientUserId(client));

    if (!g_bFixingTeams || !IsNewGame())
        return;

    CreateTimer(1.0, FixTeam_Timer);
}

Action JoinedTeam_Timer(Handle timer, any userId)
{
    int client = GetClientOfUserId(userId);

    if (IsPlayerClient(client) && IsSurvivorOrInfected(GetClientTeam(client)))
        g_bChoseSpectators[client] = false;

    return Plugin_Stop;
}

Action Spectate_Callback(int client, const char[] command, int args)
{
    if (IsValidClient(client) && IsSurvivorOrInfected(GetClientTeam(client)))
        g_bChoseSpectators[client] = true;

    return Plugin_Continue;
}

Action JoinTeam_Callback(int client, const char[] command, int args)
{
    char team[16];
    GetCmdArg(1, team, sizeof(team));

    if (IsValidClient(client) && (StringToInt(team) == L4D_TEAM_SPECTATOR || StrEqual(team, "spectator", false)))
        g_bChoseSpectators[client] = true;

    return Plugin_Continue;
}

public void L4D2Afk_OnMovedToSpectator(int client)
{
    if (g_cvFillAfkSlot.BoolValue)
        CreateTimer(FILL_AFK_SLOT_DELAY, FillAfkSlot_Timer, _, TIMER_FLAG_NO_MAPCHANGE);
}

public void L4D2Afk_OnReturned(int client)
{
    if (g_bFixingTeams)
        FixTeams();
}

Action FillAfkSlot_Timer(Handle timer)
{
    if (IsChampionshipGame() || !IsInReady() || !IsNewGame() || GameRules_GetProp("m_bInSecondHalfOfRound") || g_bMixInProgress)
        return Plugin_Stop;

    RemoveExpiredPlayers();

    Player player;

    for (int i = 0; i < g_aQueue.Length; i++)
    {
        g_aQueue.GetArray(i, player);

        int client = GetClientUsingSteamId(player.steamId);
        if (client == -1 || GetClientTeam(client) != L4D_TEAM_SPECTATOR)
            continue;

        if (g_bChoseSpectators[client] || !L4D2Afk_IsPresent(client) || HasInvalidLerp(client))
            continue;

        if (!MoveToFirstOpenTeam(client))
            return Plugin_Stop;

        if (!IsSurvivorOrInfected(GetClientTeam(client)))
            continue;

        LogMessage("%L took the slot of who was away", client);
        CPrintToChatAll(SLOT_TAG, "SlotFilled", client);
        return Plugin_Stop;
    }

    return Plugin_Stop;
}

Action WinningTeam_Timer(Handle timer)
{
    if (IsServerKeptForChampionship())
        g_bChampionshipGame = true;

    if (g_bChampionshipGame || IsNewGame() || !L4D_HasMapStarted())
        return Plugin_Continue;

    g_iWinningTeam = GetWinningTeam();

    return Plugin_Continue;
}

Action EnableFixTeam_Timer(Handle timer)
{
    if (!IsNewGame())
        return Plugin_Stop;

    g_bChampionshipGame = IsServerKeptForChampionship();

    if (g_iWinningTeam == NO_WINNER)
        return Plugin_Stop;

    ReorganizeQueue();

    if (g_bChampionshipGame)
    {
        ForgetGame();
        return Plugin_Stop;
    }

    g_bFixingTeams = true;
    FixTeams();
    CreateTimer(FIX_TEAMS_DURATION, DisableFixTeam_Timer);

    return Plugin_Stop;
}

Action DisableFixTeam_Timer(Handle timer)
{
    g_bFixingTeams = false;

    return Plugin_Continue;
}

Action FixTeam_Timer(Handle timer)
{
    FixTeams();

    return Plugin_Continue;
}

Action PrintQueueCmd(int client, int args)
{
    if (!IsPlayerClient(client))
        return Plugin_Handled;

    if (IsChampionshipGame())
    {
        PrintQueueIsOff(client);
        return Plugin_Handled;
    }

    PrintQueue(client);

    return Plugin_Handled;
}

Action RequestSlotCmd(int client, int args)
{
    if (!IsPlayerClient(client))
        return Plugin_Handled;

    if (IsChampionshipGame())
    {
        PrintQueueIsOff(client);
        return Plugin_Handled;
    }

    if (g_bRoundOver)
        return Plugin_Handled;

    if (g_bFixingTeams)
    {
        CPrintToChat(client, SLOT_TAG, "SlotFixing");
        return Plugin_Handled;
    }

    if (g_bMixInProgress)
    {
        CPrintToChat(client, SLOT_TAG, "SlotNotAvailable");
        return Plugin_Handled;
    }

    if (HasInvalidLerp(client))
    {
        CPrintToChat(client, SLOT_TAG, "SlotInvalidLerp", LM_GetCurrentLerpTime(client) * 1000.0, g_cvMinLerp.FloatValue * 1000.0, g_cvMaxLerp.FloatValue * 1000.0);
        return Plugin_Handled;
    }

    if (IsInReady() && IsNewGame())
        return RequestSlotReadyUp(client);

    return RequestSlotInGame(client);
}

Action RequestSlotReadyUp(int client)
{
    int currentTeam = GetClientTeam(client);
    if (IsSurvivorOrInfected(currentTeam))
        return Plugin_Handled;

    if (MoveToFirstOpenTeam(client))
    {
        CPrintToChat(client, SLOT_TAG, "SlotJoined");
        return Plugin_Handled;
    }

    RemoveExpiredPlayers();

    char steamId[STEAM_ID_LENGTH];
    if (!GetSteamId(client, steamId, sizeof(steamId)))
        return Plugin_Handled;

    int requesterIndex = FindInQueue(steamId);
    if (requesterIndex == -1)
        return Plugin_Handled;

    int lastClient = -1;

    Player player;

    for (int i = g_aQueue.Length - 1; i > requesterIndex; i--)
    {
        g_aQueue.GetArray(i, player);

        int c = GetClientUsingSteamId(player.steamId);
        if (c == -1)
            continue;

        int team = GetClientTeam(c);
        if (IsSurvivorOrInfected(team))
        {
            lastClient = c;
            break;
        }
    }

    if (lastClient == -1)
    {
        CPrintToChat(client, SLOT_TAG, "SlotAllAhead");
        return Plugin_Handled;
    }

    ClaimSlot(client, lastClient, GetClientTeam(lastClient));

    return Plugin_Handled;
}

Action RequestSlotInGame(int client)
{
    char steamId[STEAM_ID_LENGTH];
    if (!GetSteamId(client, steamId, sizeof(steamId)))
        return Plugin_Handled;

    if (!IsStarter(steamId))
    {
        CPrintToChat(client, SLOT_TAG, "SlotStartersOnly");
        return Plugin_Handled;
    }

    int targetTeam = StarterCurrentTeam(steamId);
    if (!IsSurvivorOrInfected(targetTeam))
        return Plugin_Handled;

    if (GetClientTeam(client) == targetTeam)
        return Plugin_Handled;

    if (NumberOfPlayersInTheTeam(targetTeam) < TeamSize())
    {
        MovePlayerToTeam(client, targetTeam);
        CPrintToChat(client, SLOT_TAG, "SlotJoined");
        return Plugin_Handled;
    }

    RemoveExpiredPlayers();

    int substitute = -1;

    Player player;

    for (int i = g_aQueue.Length - 1; i >= 0; i--)
    {
        g_aQueue.GetArray(i, player);

        if (IsStarter(player.steamId))
            continue;

        int c = GetClientUsingSteamId(player.steamId);
        if (c == -1 || c == client)
            continue;

        if (GetClientTeam(c) != targetTeam)
            continue;

        substitute = c;
        break;
    }

    if (substitute == -1)
        return Plugin_Handled;

    if (IsControllingTank(substitute))
    {
        CPrintToChat(client, SLOT_TAG, "SlotTankControlled", substitute);
        return Plugin_Handled;
    }

    ClaimSlot(client, substitute, targetTeam);

    return Plugin_Handled;
}

public void OnMixStarted()
{
    g_bFixingTeams = false;
    g_bMixInProgress = true;
}

public void OnMixStopped()
{
    g_bMixInProgress = false;
}

public void OnRoundIsLive()
{
    g_bFixingTeams = false;
    g_bMixInProgress = false;

    ClearClaims();

    if (!IsNewGame())
        return;

    if (IsChampionshipGame())
    {
        ForgetGame();
        return;
    }

    SnapshotTeams();
    SendTeams();
}

public void OnClientPutInServer(int client)
{
    g_bChoseSpectators[client] = false;
}

public void OnClientPostAdminCheck(int client)
{
    Enqueue(client);
}

Action SuggestSlotCommand_Timer(Handle timer)
{
    if (IsChampionshipGame() || !IsInReady() || !IsNewGame() || PlayersInGame() <= Slots())
        return Plugin_Stop;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPlayerClient(client))
            continue;

        if (GetClientTeam(client) != L4D_TEAM_SPECTATOR)
            continue;

        CPrintToChat(client, SLOT_TAG, "SlotSuggestion");
    }

    return Plugin_Stop;
}

public void OnClientDisconnect(int client)
{
    if (!IsPlayerClient(client))
        return;

    char steamId[STEAM_ID_LENGTH];
    if (!GetSteamId(client, steamId, sizeof(steamId)))
        return;

    SendPlayer(QUEUE_DISCONNECTIONS_PATH, steamId);

    int index = FindInQueue(steamId);
    if (index == -1)
        return;

    Player player;
    g_aQueue.GetArray(index, player);

    player.expiresAt = GetTime() + g_cvDisconnectTimeout.IntValue;
    g_aQueue.SetArray(index, player);
}

void Enqueue(int client)
{
    if (!IsPlayerClient(client))
        return;

    char steamId[STEAM_ID_LENGTH];
    if (!GetSteamId(client, steamId, sizeof(steamId)))
        return;

    EnqueueLocal(steamId);
    SendPlayer(QUEUE_CONNECTIONS_PATH, steamId);
}

void EnqueueLocal(const char[] steamId)
{
    RemoveExpiredPlayers();

    Player player;

    int index = FindInQueue(steamId);
    if (index != -1)
    {
        g_aQueue.GetArray(index, player);
        player.expiresAt = 0;
        g_aQueue.SetArray(index, player);
        return;
    }

    strcopy(player.steamId, sizeof(player.steamId), steamId);
    player.expiresAt = 0;

    g_aQueue.PushArray(player);
}

int ExpiresAtFor(const char[] steamId)
{
    if (GetClientUsingSteamId(steamId) != -1)
        return 0;

    return GetTime() + g_cvDisconnectTimeout.IntValue;
}

void RemoveExpiredPlayers()
{
    int now = GetTime();
    Player player;

    for (int i = 0; i < g_aQueue.Length; )
    {
        g_aQueue.GetArray(i, player);

        if (player.expiresAt != 0 && now >= player.expiresAt)
            g_aQueue.Erase(i);
        else
            i++;
    }
}

void SnapshotTeams()
{
    g_iWinningTeam = NO_WINNER;
    g_aTeamA.Clear();
    g_aTeamB.Clear();

    int teamA = CurrentSideOf(0);
    int teamB = CurrentSideOf(1);

    char steamId[STEAM_ID_LENGTH];

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPlayerClient(client))
            continue;

        if (!GetSteamId(client, steamId, sizeof(steamId)))
            continue;

        int team = GetClientTeam(client);

        if (team == teamA)
            g_aTeamA.PushString(steamId);
        else if (team == teamB)
            g_aTeamB.PushString(steamId);
    }
}

void ReorganizeQueue()
{
    RemoveExpiredPlayers();

    if (g_iWinningTeam == NO_WINNER || (g_aTeamA.Length == 0 && g_aTeamB.Length == 0))
        return;

    ArrayList winners = (g_iWinningTeam == 1) ? g_aTeamB : g_aTeamA;
    ArrayList losers = (g_iWinningTeam == 1) ? g_aTeamA : g_aTeamB;

    char steamId[STEAM_ID_LENGTH];
    Player player;

    for (int i = 0; i < g_aQueue.Length; )
    {
        g_aQueue.GetArray(i, player);

        if (winners.FindString(player.steamId) != -1)
        {
            g_aQueue.Erase(i);
            continue;
        }

        if (losers.FindString(player.steamId) != -1)
        {
            g_aQueue.Erase(i);
            continue;
        }

        i++;
    }

    for (int i = 0; i < winners.Length; i++)
    {
        winners.GetString(i, steamId, sizeof(steamId));

        strcopy(player.steamId, sizeof(player.steamId), steamId);
        player.expiresAt = ExpiresAtFor(steamId);

        if (g_aQueue.Length == 0)
        {
            g_aQueue.PushArray(player);
        }
        else
        {
            g_aQueue.ShiftUp(0);
            g_aQueue.SetArray(0, player);
        }
    }

    losers.Sort(Sort_Random, Sort_String);

    for (int i = 0; i < losers.Length; i++)
    {
        losers.GetString(i, steamId, sizeof(steamId));

        strcopy(player.steamId, sizeof(player.steamId), steamId);
        player.expiresAt = ExpiresAtFor(steamId);

        g_aQueue.PushArray(player);
    }

    SendReorganize(winners.Length, losers.Length);

    ForgetGame();
}

void ForgetGame()
{
    g_iWinningTeam = NO_WINNER;
    g_aTeamA.Clear();
    g_aTeamB.Clear();
}

int FindInQueue(const char[] steamId)
{
    Player player;

    for (int i = 0; i < g_aQueue.Length; i++)
    {
        g_aQueue.GetArray(i, player);

        if (StrEqual(player.steamId, steamId))
            return i;
    }

    return -1;
}

bool IsStarter(const char[] steamId)
{
    return g_aTeamA.FindString(steamId) != -1 || g_aTeamB.FindString(steamId) != -1;
}

int StarterCurrentTeam(const char[] steamId)
{
    if (g_aTeamA.FindString(steamId) != -1)
        return CurrentSideOf(0);

    if (g_aTeamB.FindString(steamId) != -1)
        return CurrentSideOf(1);

    return L4D_TEAM_SPECTATOR;
}

int CurrentSideOf(int campaignTeam)
{
    int flipped = GameRules_GetProp("m_bAreTeamsFlipped");

    if (campaignTeam == 0)
        return flipped ? L4D_TEAM_INFECTED : L4D_TEAM_SURVIVOR;

    return flipped ? L4D_TEAM_SURVIVOR : L4D_TEAM_INFECTED;
}

int GetClientUsingSteamId(const char[] steamId)
{
    char current[STEAM_ID_LENGTH];

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPlayerClient(client))
            continue;

        if (!GetSteamId(client, current, sizeof(current)))
            continue;

        if (StrEqual(steamId, current))
            return client;
    }

    return -1;
}

void PrintQueue(int target)
{
    RemoveExpiredPlayers();

    if (g_aQueue.Length == 0 || g_aQueue.Length <= Slots())
        return;

    Player player;
    char output[MAX_QUEUE_MESSAGE_LENGTH];
    bool firstMessage = true;

    for (int i = 0, position = 1; i < g_aQueue.Length; i++)
    {
        g_aQueue.GetArray(i, player);

        if (IsStarter(player.steamId))
            continue;

        int client = GetClientUsingSteamId(player.steamId);
        if (client == -1)
            continue;

        char color[16] = "{default}";

        int team = GetClientTeam(client);

        if (IsSurvivorOrInfected(team))
            color = "{blue}";

        char entry[128];
        Format(entry, sizeof(entry), "{olive}%dº %s%N", position, color, client);

        if (strlen(output) != 0 && strlen(output) + 1 + strlen(entry) >= MAX_QUEUE_MESSAGE_LENGTH)
        {
            SendQueueLine(target, output, firstMessage);

            output = "";
            firstMessage = false;
        }

        if (strlen(output) == 0)
            strcopy(output, sizeof(output), entry);
        else
            Format(output, sizeof(output), "%s %s", output, entry);

        position++;
    }

    if (strlen(output) == 0)
        return;

    SendQueueLine(target, output, firstMessage);
}

void PrintQueueIsOff(int client)
{
    CPrintToChat(client, "{orange}%t {default}%t", "Queue", "ChampionshipGame");
}

void SendQueueLine(int target, const char[] line, bool withHeader)
{
    if (withHeader)
    {
        if (target == 0)
            CPrintToChatAll(QUEUE_TAG, line);
        else
            CPrintToChat(target, QUEUE_TAG, line);
    }
    else if (target == 0)
        CPrintToChatAll("%s", line);
    else
        CPrintToChat(target, "%s", line);
}

void FixTeams()
{
    if (IsChampionshipGame())
    {
        g_bFixingTeams = false;
        return;
    }

    RemoveExpiredPlayers();

    if (TeamsAreExactlyQueueFront())
    {
        g_bFixingTeams = false;
        return;
    }

    if (!MustFixTheTeams())
        return;

    g_bFixingTeams = false;

    int slots = Slots();
    int[] nextPlayers = new int[slots];

    for (int np = 0; np < slots; np++)
        nextPlayers[np] = -1;

    Player player;

    for (int i = 0, np = 0; i < g_aQueue.Length && np < slots; i++)
    {
        g_aQueue.GetArray(i, player);

        int client = GetClientUsingSteamId(player.steamId);
        if (client == -1 || HasInvalidLerp(client) || IsAway(client))
            continue;

        nextPlayers[np++] = client;
    }

    bool found = false;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPlayerClient(client) || GetClientTeam(client) == L4D_TEAM_SPECTATOR)
            continue;

        found = false;

        for (int np = 0; !found && np < slots; np++)
            found = nextPlayers[np] == client;

        if (!found)
            MovePlayerToTeam(client, L4D_TEAM_SPECTATOR);
    }

    for (int np = 0; np < slots; np++)
    {
        int client = nextPlayers[np];

        if (client == -1 || GetClientTeam(client) != L4D_TEAM_SPECTATOR)
            continue;

        MoveToFirstOpenTeam(client);
    }

    g_bFixingTeams = !TeamsAreExactlyQueueFront();
}

bool MustFixTheTeams()
{
    if (!g_bFixingTeams)
        return false;

    int availableSlots = Slots();

    if (g_aQueue.Length <= availableSlots)
        return false;

    Player player;

    for (int i = 0; i < g_aQueue.Length && availableSlots > 0; i++)
    {
        g_aQueue.GetArray(i, player);

        int client = GetClientUsingSteamId(player.steamId);
        if (client == -1 || HasInvalidLerp(client) || IsAway(client))
            continue;

        if (GetClientTeam(client) == L4D_TEAM_SPECTATOR)
            return true;

        availableSlots--;
    }

    return false;
}

bool TeamsAreExactlyQueueFront()
{
    int slots = Slots();

    if (g_aQueue.Length < slots)
        return false;

    if (NumberOfPlayersInTheTeam(L4D_TEAM_SURVIVOR) + NumberOfPlayersInTheTeam(L4D_TEAM_INFECTED) != slots)
        return false;

    Player player;

    for (int i = 0; i < slots; i++)
    {
        g_aQueue.GetArray(i, player);

        int client = GetClientUsingSteamId(player.steamId);
        if (client == -1)
            return false;

        int team = GetClientTeam(client);
        if (!IsSurvivorOrInfected(team))
            return false;
    }

    return true;
}

void MovePlayerToTeam(int client, int team)
{
    if (team != L4D_TEAM_SPECTATOR && NumberOfPlayersInTheTeam(team) >= TeamSize())
        return;

    switch (team)
    {
        case L4D_TEAM_SPECTATOR:
            ChangeClientTeam(client, L4D_TEAM_SPECTATOR);

        case L4D_TEAM_SURVIVOR:
            FakeClientCommand(client, "jointeam 2");

        case L4D_TEAM_INFECTED:
            ChangeClientTeam(client, L4D_TEAM_INFECTED);
    }
}

bool ClaimSlot(int client, int bumped, int team)
{
    if (g_iClaims[client][bumped] >= g_cvMaxClaims.IntValue)
    {
        CPrintToChat(client, SLOT_TAG, "SlotClaimLimit", bumped);
        return false;
    }

    MovePlayerToTeam(bumped, L4D_TEAM_SPECTATOR);
    MovePlayerToTeam(client, team);

    g_iClaims[client][bumped]++;

    CPrintToChat(client, SLOT_TAG, "SlotClaimed", bumped);
    CPrintToChat(bumped, SLOT_TAG, "SlotLost", client);

    return true;
}

void ClearClaims()
{
    for (int i = 0; i <= MaxClients; i++)
        for (int j = 0; j <= MaxClients; j++)
            g_iClaims[i][j] = 0;
}

bool MoveToFirstOpenTeam(int client)
{
    int teamSize = TeamSize();

    for (int team = L4D_TEAM_SURVIVOR; team <= L4D_TEAM_INFECTED; team++)
    {
        if (NumberOfPlayersInTheTeam(team) < teamSize)
        {
            MovePlayerToTeam(client, team);
            return true;
        }
    }

    return false;
}

bool IsAway(int client)
{
    return g_bAfkIsAvailable && L4D2Afk_IsAway(client);
}

bool HasInvalidLerp(int client)
{
    if (!g_bLerpMonitorIsAvailable || g_cvMinLerp == null || g_cvMaxLerp == null)
        return false;

    float lerp = LM_GetCurrentLerpTime(client);

    return lerp < g_cvMinLerp.FloatValue || lerp > g_cvMaxLerp.FloatValue;
}

int NumberOfPlayersInTheTeam(int team)
{
    int count = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPlayerClient(client) || GetClientTeam(client) != team)
            continue;

        count++;
    }

    return count;
}

bool IsSurvivorOrInfected(int team)
{
    return team == L4D_TEAM_SURVIVOR || team == L4D_TEAM_INFECTED;
}

int PlayersInGame()
{
    int count = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client))
            count++;
    }

    return count;
}

bool IsControllingTank(int client)
{
    if (GetClientTeam(client) != L4D_TEAM_INFECTED || !IsPlayerAlive(client))
        return false;

    return GetEntProp(client, Prop_Send, "m_zombieClass") == view_as<int>(L4D2ZombieClass_Tank);
}

bool IsChampionshipGame()
{
    return g_bChampionshipGame || IsServerKeptForChampionship();
}

bool IsServerKeptForChampionship()
{
    ConVar championshipGame = FindConVar(CHAMPIONSHIP_GAME_CVAR);

    return championshipGame != null && championshipGame.BoolValue;
}

bool IsNewGame()
{
    return L4D2Direct_GetVSCampaignScore(0) == 0
        && L4D2Direct_GetVSCampaignScore(1) == 0;
}

int GetWinningTeam()
{
    return GetTeamAScore() >= GetTeamBScore() ? 0 : 1;
}

int GetTeamAScore()
{
    return GetTeamTotalScore(0, 1);
}

int GetTeamBScore()
{
    return GetTeamTotalScore(1, 2);
}

int GetTeamTotalScore(int campaignTeam, int logicalTeam)
{
    int score = L4D2Direct_GetVSCampaignScore(campaignTeam);

    if (g_bRoundOver)
        return score;

    int mapScore = L4D_GetTeamScore(logicalTeam);

    if (mapScore > 0)
        score += mapScore;

    return score;
}

bool GetSteamId(int client, char[] buffer, int maxlength)
{
    if (!GetClientAuthId(client, AuthId_SteamID64, buffer, maxlength))
        return false;

    return strlen(buffer) != 0 && !StrEqual(buffer, "BOT");
}

int Slots()
{
    return TeamSize() * 2;
}

int TeamSize()
{
    return GetConVarInt(FindConVar("survivor_limit"));
}

bool IsValidClient(int client)
{
    if (client <= 0 || client > MaxClients)
        return false;

    return IsClientInGame(client);
}

bool IsPlayerClient(int client)
{
    if (!IsValidClient(client) || IsFakeClient(client))
        return false;

    return !g_bBroadcastAccountsIsAvailable || !L4D2Broadcast_IsBroadcastAccount(client);
}

void LoadQueue()
{
    g_aQueue.Clear();
    ForgetGame();

    char steamId[STEAM_ID_LENGTH];

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && GetSteamId(client, steamId, sizeof(steamId)))
            EnqueueLocal(steamId);
    }

    SendPlayers(HubCall_Load);
}

Action Sync_Timer(Handle timer)
{
    if (g_bSending || g_bRetryScheduled || g_hPendingBodies.Length > 0 || PlayersInGame() == 0)
        return Plugin_Continue;

    SendPlayers(HubCall_Sync);

    return Plugin_Continue;
}

void SendPlayer(const char[] path, const char[] steamId)
{
    JSONObject body = new JSONObject();

    body.SetString("player", steamId);
    body.SetInt("timeout", g_cvDisconnectTimeout.IntValue);

    Push(HubCall_Event, HubMethod_Post, path, body);
}

void SendPlayers(HubCall call)
{
    Push(call, HubMethod_Put, QUEUE_PLAYERS_PATH, PlayersBody());
}

JSONObject PlayersBody()
{
    JSONArray players = new JSONArray();
    char steamId[STEAM_ID_LENGTH];
    Player player;

    for (int i = 0; i < g_aQueue.Length; i++)
    {
        g_aQueue.GetArray(i, player);

        if (GetClientUsingSteamId(player.steamId) != -1)
            players.PushString(player.steamId);
    }

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && GetSteamId(client, steamId, sizeof(steamId)) && FindInQueue(steamId) == -1)
            players.PushString(steamId);
    }

    JSONObject body = new JSONObject();

    body.Set("players", players);
    body.SetInt("timeout", g_cvDisconnectTimeout.IntValue);

    delete players;

    return body;
}

void SendTeams()
{
    JSONArray teamA = TeamToJson(g_aTeamA);
    JSONArray teamB = TeamToJson(g_aTeamB);

    JSONObject body = new JSONObject();

    body.Set("teamA", teamA);
    body.Set("teamB", teamB);

    delete teamA;
    delete teamB;

    Push(HubCall_Event, HubMethod_Put, QUEUE_TEAMS_PATH, body);
}

JSONArray TeamToJson(ArrayList team)
{
    JSONArray players = new JSONArray();
    char steamId[STEAM_ID_LENGTH];

    for (int i = 0; i < team.Length; i++)
    {
        team.GetString(i, steamId, sizeof(steamId));
        players.PushString(steamId);
    }

    return players;
}

void SendWinner()
{
    JSONObject body = new JSONObject();

    body.SetInt("winningTeam", g_iWinningTeam);

    Push(HubCall_Event, HubMethod_Put, QUEUE_WINNER_PATH, body);
}

void SendReorganize(int winners, int losers)
{
    JSONArray front = new JSONArray();
    JSONArray back = new JSONArray();
    Player player;

    for (int i = 0; i < winners && i < g_aQueue.Length; i++)
    {
        g_aQueue.GetArray(i, player);
        front.PushString(player.steamId);
    }

    for (int i = g_aQueue.Length - losers; i < g_aQueue.Length; i++)
    {
        if (i < winners)
            continue;

        g_aQueue.GetArray(i, player);
        back.PushString(player.steamId);
    }

    JSONObject body = new JSONObject();

    body.Set("winners", front);
    body.Set("losers", back);
    body.SetInt("timeout", g_cvDisconnectTimeout.IntValue);

    delete front;
    delete back;

    Push(HubCall_Event, HubMethod_Post, QUEUE_REORGANIZE_PATH, body);
}

void Push(HubCall call, HubMethod method, const char[] path, JSONObject body)
{
    if (!PlayStatsHub_IsConfigured())
    {
        delete body;
        return;
    }

    if (g_hPendingBodies.Length >= PENDING_MAX)
    {
        LogError("The site did not answer and %d changes of the queue are waiting; this one was dropped", PENDING_MAX);
        delete body;
        return;
    }

    g_hPendingPaths.PushString(path);
    g_hPendingMethods.Push(method);
    g_hPendingCalls.Push(call);
    g_hPendingBodies.Push(body);

    SendNext();
}

void PushFront(HubCall call, HubMethod method, const char[] path, JSONObject body)
{
    if (g_hPendingBodies.Length == 0)
    {
        g_hPendingPaths.PushString(path);
        g_hPendingMethods.Push(method);
        g_hPendingCalls.Push(call);
        g_hPendingBodies.Push(body);
        return;
    }

    g_hPendingPaths.ShiftUp(0);
    g_hPendingMethods.ShiftUp(0);
    g_hPendingCalls.ShiftUp(0);
    g_hPendingBodies.ShiftUp(0);

    g_hPendingPaths.SetString(0, path);
    g_hPendingMethods.Set(0, method);
    g_hPendingCalls.Set(0, call);
    g_hPendingBodies.Set(0, body);
}

void SendNext()
{
    if (g_bSending || g_bRetryScheduled || g_hPendingBodies.Length == 0)
        return;

    char path[PATH_LENGTH];
    g_hPendingPaths.GetString(0, path, sizeof(path));

    HTTPRequest request = PlayStatsHub_CreateShortRequest(path);
    if (request == null)
    {
        ClearPending();
        return;
    }

    JSONObject body = view_as<JSONObject>(g_hPendingBodies.Get(0));
    HubMethod method = view_as<HubMethod>(g_hPendingMethods.Get(0));

    g_bSending = true;

    if (method == HubMethod_Put)
        request.Put(body, Hub_Response);
    else
        request.Post(body, Hub_Response);
}

void Hub_Response(HTTPResponse response, any value)
{
    g_bSending = false;

    if (g_hPendingBodies.Length == 0)
        return;

    HubCall call = view_as<HubCall>(g_hPendingCalls.Get(0));
    HTTPStatus status = response.Status;

    if (status == HTTPStatus_Invalid || status == HTTPStatus_RequestTimeout || status == HTTPStatus_TooManyRequests || status >= HTTPStatus_InternalServerError)
    {
        if (!g_bFailing)
            LogError("The site did not answer the queue (HTTP %d); the changes wait and are sent again every %.0f seconds", status, RETRY_INTERVAL);

        g_bFailing = true;

        ScheduleRetry();
        return;
    }

    g_bFailing = false;

    if (status != HTTPStatus_OK)
    {
        if (!g_bRejected)
        {
            char path[PATH_LENGTH];
            g_hPendingPaths.GetString(0, path, sizeof(path));

            LogError("The site refused %s (HTTP %d); check the address, the token and that the Shared queue module is on", path, status);
        }

        g_bRejected = true;
    }
    else
    {
        g_bRejected = false;
    }

    DropFirst();

    bool answered = status == HTTPStatus_OK && PlayStatsHub_HasJson(response);
    bool replace = answered && g_hPendingBodies.Length == 0;

    SendNext();

    if (!answered)
        return;

    JSONObject state = view_as<JSONObject>(response.Data);

    if (call == HubCall_Load)
        ApplyGame(state);

    if (replace)
        ApplyQueue(state);
}

void ScheduleRetry()
{
    if (g_bRetryScheduled)
        return;

    g_bRetryScheduled = true;
    CreateTimer(RETRY_INTERVAL, Retry_Timer);
}

Action Retry_Timer(Handle timer)
{
    g_bRetryScheduled = false;

    if (!PlayStatsHub_IsConfigured())
        ClearPending();
    else if (g_hPendingBodies.Length > 0 && view_as<HubCall>(g_hPendingCalls.Get(0)) == HubCall_Event)
        PushFront(HubCall_Sync, HubMethod_Put, QUEUE_PLAYERS_PATH, PlayersBody());

    SendNext();

    return Plugin_Stop;
}

void DropFirst()
{
    JSONObject body = view_as<JSONObject>(g_hPendingBodies.Get(0));
    delete body;

    g_hPendingPaths.Erase(0);
    g_hPendingMethods.Erase(0);
    g_hPendingCalls.Erase(0);
    g_hPendingBodies.Erase(0);
}

void ClearPending()
{
    while (g_hPendingBodies.Length > 0)
        DropFirst();
}

void ApplyQueue(JSONObject state)
{
    if (!state.HasKey("players"))
        return;

    JSONArray players = view_as<JSONArray>(state.Get("players"));
    if (players == null)
        return;

    int now = GetTime();
    Player player;

    g_aQueue.Clear();

    for (int i = 0; i < players.Length; i++)
    {
        JSONObject item = view_as<JSONObject>(players.Get(i));

        bool read = item.HasKey("communityId") && item.GetString("communityId", player.steamId, sizeof(player.steamId));
        int expiresIn = item.HasKey("expiresIn") ? item.GetInt("expiresIn") : 0;

        delete item;

        if (!read || player.steamId[0] == '\0' || FindInQueue(player.steamId) != -1)
            continue;

        if (GetClientUsingSteamId(player.steamId) != -1)
            player.expiresAt = 0;
        else
            player.expiresAt = now + (expiresIn > 0 ? expiresIn : g_cvDisconnectTimeout.IntValue);

        g_aQueue.PushArray(player);
    }

    delete players;

    char steamId[STEAM_ID_LENGTH];

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && GetSteamId(client, steamId, sizeof(steamId)) && FindInQueue(steamId) == -1)
            EnqueueLocal(steamId);
    }
}

void ApplyGame(JSONObject state)
{
    if (g_aTeamA.Length != 0 || g_aTeamB.Length != 0 || g_iWinningTeam != NO_WINNER)
        return;

    ReadTeam(state, "teamA", g_aTeamA);
    ReadTeam(state, "teamB", g_aTeamB);

    g_iWinningTeam = state.HasKey("winningTeam") ? state.GetInt("winningTeam") : NO_WINNER;

    if (g_iWinningTeam != 0 && g_iWinningTeam != 1)
        g_iWinningTeam = NO_WINNER;
}

void ReadTeam(JSONObject state, const char[] key, ArrayList team)
{
    if (!state.HasKey(key))
        return;

    JSONArray players = view_as<JSONArray>(state.Get(key));
    if (players == null)
        return;

    char steamId[STEAM_ID_LENGTH];

    for (int i = 0; i < players.Length; i++)
    {
        if (players.GetString(i, steamId, sizeof(steamId)) && steamId[0] != '\0')
            team.PushString(steamId);
    }

    delete players;
}

Action StatusCmd(int args)
{
    RemoveExpiredPlayers();

    int now = GetTime();
    Player player;

    PrintToServer("Queue of this server: %d players, %d requests waiting for the site%s", g_aQueue.Length, g_hPendingBodies.Length, g_bFailing ? ", the site is not answering" : "");

    for (int i = 0; i < g_aQueue.Length; i++)
    {
        g_aQueue.GetArray(i, player);

        int client = GetClientUsingSteamId(player.steamId);

        if (client != -1)
            PrintToServer("%2d. %s %N%s", i + 1, player.steamId, client, IsStarter(player.steamId) ? " (starter)" : "");
        else if (player.expiresAt == 0)
            PrintToServer("%2d. %s connecting%s", i + 1, player.steamId, IsStarter(player.steamId) ? " (starter)" : "");
        else
            PrintToServer("%2d. %s not connected, leaves in %d s%s", i + 1, player.steamId, player.expiresAt - now, IsStarter(player.steamId) ? " (starter)" : "");
    }

    if (IsChampionshipGame())
        PrintToServer("This is a championship game: the queue does not touch the teams.");

    PrintToServer("Team A: %d, team B: %d, winning team: %d", g_aTeamA.Length, g_aTeamB.Length, g_iWinningTeam);

    return Plugin_Handled;
}
