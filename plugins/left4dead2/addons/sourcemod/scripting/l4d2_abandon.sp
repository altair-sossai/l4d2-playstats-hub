#pragma semicolon 1
#pragma newdecls required

#include <sourcemod>
#include <left4dhooks>
#include <readyup>
#undef REQUIRE_PLUGIN
#include <lerpmonitor>
#include <l4d2_broadcast_accounts>
#include <l4d2_afk_to_spec>
#include <l4d2_early_victory>
#include <l4d2_vote_kick>
#define REQUIRE_PLUGIN
#include <colors>
#include <l4d2_playstats_hub>

#define SETTINGS_PATH "/api/abandons/settings"
#define REPORT_PATH "/api/abandons"
#define STATUS_COMMAND "sm_abandon_status"
#define LERPMONITOR_LIBRARY "lerpmonitor"
#define BROADCAST_ACCOUNTS_LIBRARY "l4d2_broadcast_accounts"
#define CHAMPIONSHIP_GAME_CVAR "l4d2_championship_game"
#define PENDING_FILE "data/l4d2_abandon_%d.txt"
#define PENDING_LIFETIME 3600
#define STEAM_ID_LENGTH 32
#define MAP_LENGTH 64
#define OUTCOME_LENGTH 16
#define DURATION_LENGTH 32
#define REASON_LENGTH 128
#define NOT_FOUND -1
#define TICK_INTERVAL 1.0
#define RETRY_INTERVAL 30.0
#define SWAP_CHECK_DELAY 1.0
#define CHOICE_LIFETIME 2.0
#define SECONDS_PLAYING_TO_RETURN 3
#define SECONDS_TO_JOIN_A_TEAM 120
#define SECONDS_OF_A_REMINDER 60
#define SECONDS_BETWEEN_SUBSTITUTE_REMINDERS 180
#define SECONDS_BETWEEN_REQUESTS 30
#define SECONDS_OF_A_COLLECTIVE_EXIT 60
#define SECONDS_BEFORE_THE_END 30
#define LOST_CONNECTIONS_OF_A_FAILURE 3
#define MAPS_OF_A_CAMPAIGN_WITH_OPTIONAL_FINALE 5
#define SMALLEST_END_MATCH_PERCENTAGE 51
#define COUNTERMEASURE_SPECTATORS 2
#define NO_STORED_LERP -1.0
#define NO_TICK -1

#define ABANDON_TAG "{orange}[%t]{default} %t", "Tag"

enum AbsenceKind
{
    Absence_None = 0,
    Absence_Quit,
    Absence_Spectators,
    Absence_Away,
    Absence_ConnectionLost
}

// Names of AbandonKind, on the site
static const char g_sKinds[][] = { "", "Quit", "Spectators", "Away", "ConnectionLost" };

// What the engine writes when the player did not choose to leave. Any other text, apart from
// "Disconnect by user.", is a kick or something of the server, which is never an abandon
static const char g_sLostConnections[][] = { "timed out", "No Steam logon", "Connection closing", "lost connection", "connection lost", "auth ticket" };

enum struct Participant
{
    char steamId[STEAM_ID_LENGTH];
    char name[MAX_NAME_LENGTH];
    char map[MAP_LENGTH];
    AbsenceKind kind;
    bool decided;
    bool excused;
    bool leftServer;
    bool inServer;
    bool matchOver;
    bool leftShort;
    bool reminded;
    int leftAt;
    int deadline;
    int secondsPlaying;
    int secondsOut;
    int secondsFull;
}

enum struct Report
{
    char steamId[STEAM_ID_LENGTH];
    char name[MAX_NAME_LENGTH];
    char map[MAP_LENGTH];
    AbsenceKind kind;
    int leftAt;
}

ArrayList g_aParticipants,
          g_aReports,
          g_aRequests;

ConVar g_cvMinLerp,
       g_cvMaxLerp;

char g_sSteamId[MAXPLAYERS + 1][STEAM_ID_LENGTH];

float g_flChoseSpectators[MAXPLAYERS + 1],
      g_flMovedForBeingAway[MAXPLAYERS + 1];

bool g_bSubstituted[MAXPLAYERS + 1],
     g_bVotedToEnd[MAXPLAYERS + 1];

int g_iNextRequest[MAXPLAYERS + 1],
    g_iSecondsPlaying[MAXPLAYERS + 1],
    g_iSettingsChangedTick[MAXPLAYERS + 1],
    g_iWentToSpectatorsTick[MAXPLAYERS + 1];

bool g_bLerpMonitorIsAvailable = false,
     g_bBroadcastAccountsIsAvailable = false,
     g_bAnswered = false,
     g_bActive = false,
     g_bApplies = false,
     g_bMatch = false,
     g_bReleased = false,
     g_bMapChecked = false,
     g_bPlacesTaken = false,
     g_bSending = false,
     g_bFailing = false;

int g_iSecondsToReturn = 300,
    g_iSecondsToReturnAfterConnectionLoss = 600,
    g_iEndMatchPercentage = 60,
    g_iNextReminder = 0;

public Plugin myinfo =
{
    name        = "L4D2 - Abandon",
    author      = "Altair Sossai",
    description = "Tells L4D2 PlayStats Hub who left a match and did not come back in time, and lets the players ask for a substitute or end the match",
    version     = "1.0.3",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

public void OnPluginStart()
{
    LoadTranslations("l4d2_abandon.phrases");

    PlayStatsHub_CreateConVars();

    g_aParticipants = new ArrayList(sizeof(Participant));
    g_aReports = new ArrayList(sizeof(Report));
    g_aRequests = new ArrayList();

    HookEvent("player_disconnect", PlayerDisconnect_Event, EventHookMode_Pre);
    HookEvent("player_team", PlayerTeam_Event, EventHookMode_Post);

    AddCommandListener(Spectate_Callback, "sm_spectate");
    AddCommandListener(Spectate_Callback, "sm_spec");
    AddCommandListener(Spectate_Callback, "sm_s");
    // caster_system moves whoever types it to the spectators
    AddCommandListener(Spectate_Callback, "sm_cast");
    AddCommandListener(Spectate_Callback, "go_away_from_keyboard");
    AddCommandListener(JoinTeam_Callback, "jointeam");

    RegConsoleCmd("sm_sub", SubstituteCmd, "Asks for a spectator to take your place in the match");
    RegConsoleCmd("sm_substituto", SubstituteCmd, "Asks for a spectator to take your place in the match");
    RegConsoleCmd("sm_accept", AcceptCmd, "Takes the place of a player who asked for a substitute");
    RegConsoleCmd("sm_aceitar", AcceptCmd, "Takes the place of a player who asked for a substitute");
    RegConsoleCmd("sm_endmatch", EndMatchCmd, "Votes to end the match, so that everyone can leave");
    RegConsoleCmd("sm_encerrar", EndMatchCmd, "Votes to end the match, so that everyone can leave");

    RegServerCmd(STATUS_COMMAND, StatusCmd, "Prints who has to stay in the match, who left it and what waits for L4D2 PlayStats Hub");

    CreateTimer(TICK_INTERVAL, Tick_Timer, _, TIMER_REPEAT);
    CreateTimer(RETRY_INTERVAL, Retry_Timer, _, TIMER_REPEAT);

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsClientInGame(client))
            RememberSteamId(client);
    }

    LoadPending();
}

public void OnPluginEnd()
{
    EndMatch(false);
    SavePending();
}

public void OnAllPluginsLoaded()
{
    g_bLerpMonitorIsAvailable = LibraryExists(LERPMONITOR_LIBRARY);
    g_bBroadcastAccountsIsAvailable = LibraryExists(BROADCAST_ACCOUNTS_LIBRARY);
}

public void OnLibraryAdded(const char[] name)
{
    SetLibrary(name, true);
}

public void OnLibraryRemoved(const char[] name)
{
    SetLibrary(name, false);
}

void SetLibrary(const char[] name, bool available)
{
    if (StrEqual(name, LERPMONITOR_LIBRARY))
        g_bLerpMonitorIsAvailable = available;
    else if (StrEqual(name, BROADCAST_ACCOUNTS_LIBRARY))
        g_bBroadcastAccountsIsAvailable = available;
}

public void OnMapStart()
{
    g_bMapChecked = false;
}

public void OnConfigsExecuted()
{
    g_cvMinLerp = FindConVar("sm_min_lerp");
    g_cvMaxLerp = FindConVar("sm_max_lerp");

    LoadSettings();
}

public void OnClientConnected(int client)
{
    g_sSteamId[client][0] = '\0';

    ForgetClient(client);
    RememberSteamId(client);

    // The server is no longer empty and may no longer restart: what is in memory is enough
    if (!IsFakeClient(client))
        DeletePending();
}

public void OnClientAuthorized(int client, const char[] auth)
{
    RememberSteamId(client);
}

public void OnClientPutInServer(int client)
{
    RememberSteamId(client);
}

// lerpmonitor and ratemonitor move a player in the frame in which the settings they refuse arrive
public void OnClientSettingsChanged(int client)
{
    g_iSettingsChangedTick[client] = GetGameTickCount();
}

// Not validated by Steam yet, so that who is coming back is known while still connecting
void RememberSteamId(int client)
{
    if (!IsFakeClient(client))
        GetClientAuthId(client, AuthId_SteamID64, g_sSteamId[client], STEAM_ID_LENGTH, false);
}

void ForgetClient(int client)
{
    g_flChoseSpectators[client] = -CHOICE_LIFETIME;
    g_flMovedForBeingAway[client] = -CHOICE_LIFETIME;
    g_iSettingsChangedTick[client] = NO_TICK;
    g_bSubstituted[client] = false;
    g_bVotedToEnd[client] = false;
    g_iNextRequest[client] = 0;
    g_iSecondsPlaying[client] = 0;
}

/* =============================================================================
 * Start and end of the match
 * ========================================================================== */

public void OnRoundIsLive()
{
    if (!IsRuleOn())
    {
        ForgetMatch();
        return;
    }

    bool newMatch = L4D_IsFirstMapInScenario() && !GameRules_GetProp("m_bInSecondHalfOfRound");

    if (newMatch)
    {
        EndMatch(false);
        g_bReleased = false;
    }

    if (g_bReleased)
        return;

    if (!AreTeamsFull())
    {
        LogMessage("The teams are not complete: nobody new counts in the match");
        return;
    }

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && IsPlaying(GetClientTeam(client)))
            Bind(client);
    }

    LogMessage("The match is live and follows %d players", g_aParticipants.Length);

    if (newMatch && g_bApplies)
        CPrintToChatAll(ABANDON_TAG, "MatchStarted");
}

// OnMixStarted comes from l4d2_mix: the teams are being made again
public void OnMixStarted()
{
    EndMatch(false);
    g_bReleased = false;
}

public void L4D2_OnEndVersusModeRound_Post()
{
    if (!GameRules_GetProp("m_bInSecondHalfOfRound"))
        return;

    if (L4D_IsMissionFinalMap())
    {
        EndMatch(true);
        g_bReleased = true;
    }
    else if (IsFinaleOptional())
    {
        LogMessage("The finale comes next and is optional: nobody has to stay until it goes live");
        EndMatch(false);
    }
}

// The players almost never play the finale of a campaign with five maps: they vote for another
// campaign instead. When they do play it, the match counts again as soon as it goes live
bool IsFinaleOptional()
{
    int maps = L4D_GetMaxChapters();

    return maps >= MAPS_OF_A_CAMPAIGN_WITH_OPTIONAL_FINALE && L4D_GetCurrentChapter() == maps - 1;
}

public void L4D2EarlyVictory_OnMatchDecided(bool surrendered)
{
    EndMatch(!surrendered);
    g_bReleased = true;
}

bool Bind(int client)
{
    if (g_sSteamId[client][0] == '\0')
        return false;

    g_bMatch = true;

    int index = FindParticipant(g_sSteamId[client]);

    Participant player;

    if (index != NOT_FOUND)
    {
        g_aParticipants.GetArray(index, player);

        if (!player.decided)
            return false;

        g_aParticipants.Erase(index);
    }

    Participant bound;

    strcopy(bound.steamId, sizeof(bound.steamId), g_sSteamId[client]);
    GetClientName(client, bound.name, sizeof(bound.name));

    g_aParticipants.PushArray(bound);

    return true;
}

// Who left before still has to come back to the server in time, unless the match was played to
// the end; losing the connection stops mattering when there is no match to go back to
void EndMatch(bool played)
{
    int now = GetTime();

    ArrayList expected = new ArrayList(sizeof(Participant));

    Participant player;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, player);

        if (played || player.decided || !player.leftServer || player.kind == Absence_None || player.kind == Absence_ConnectionLost)
            continue;

        if (now - player.leftAt < SECONDS_BEFORE_THE_END || IsExcused(player))
            continue;

        player.matchOver = true;
        expected.PushArray(player);
    }

    if (g_bMatch)
        LogMessage("The match is over (%s): %d players still have to come back", played ? "played to the end" : "ended before", expected.Length);

    delete g_aParticipants;
    g_aParticipants = expected;

    g_bMatch = false;
    g_aRequests.Clear();

    for (int client = 1; client <= MaxClients; client++)
        g_bVotedToEnd[client] = false;
}

// Until the site answers, who was in the file still waits
void ForgetMatch()
{
    if (!g_bAnswered)
        return;

    g_aParticipants.Clear();
    g_aRequests.Clear();
    g_bMatch = false;
}

// The first map of a campaign is always another match, however the server got to it
void CheckNewMatch()
{
    if (g_bMapChecked || !L4D_HasMapStarted())
        return;

    g_bMapChecked = true;

    if (L4D_IsFirstMapInScenario())
        EndMatch(false);
}

/* =============================================================================
 * Who leaves
 * ========================================================================== */

// OnClientDisconnect also runs for everyone on a map change, when nobody is leaving
Action PlayerDisconnect_Event(Event event, const char[] name, bool dontBroadcast)
{
    int client = GetClientOfUserId(event.GetInt("userid"));
    if (client < 1 || IsFakeClient(client))
        return Plugin_Continue;

    char reason[REASON_LENGTH];
    event.GetString("reason", reason, sizeof(reason));

    CheckNewMatch();
    LeftServer(client, reason);
    ForgetClient(client);

    if (!IsAnyoneElseConnected(client))
        SavePending();

    return Plugin_Continue;
}

void LeftServer(int client, const char[] reason)
{
    if (!IsRuleOn())
        return;

    int index = FindParticipant(g_sSteamId[client]);
    if (index == NOT_FOUND)
        return;

    Participant player;
    g_aParticipants.GetArray(index, player);

    if (player.decided)
        return;

    AbsenceKind kind = KindOf(reason);

    if (kind == Absence_None || IsClientInKickQueue(client))
    {
        LogMessage("%s (%s) was taken out of the match by the server and is not expected back: %s", player.name, player.steamId, reason);
        Excuse(index, Absence_Quit);
        return;
    }

    if (player.kind == Absence_None)
    {
        StartAbsence(index, kind);
        return;
    }

    player.leftServer = true;
    player.inServer = false;
    g_aParticipants.SetArray(index, player);
}

AbsenceKind KindOf(const char[] reason)
{
    if (StrContains(reason, "Disconnect by user", false) != -1)
        return Absence_Quit;

    for (int i = 0; i < sizeof(g_sLostConnections); i++)
    {
        if (StrContains(reason, g_sLostConnections[i], false) != -1)
            return Absence_ConnectionLost;
    }

    return Absence_None;
}

void PlayerTeam_Event(Event event, const char[] name, bool dontBroadcast)
{
    if (event.GetBool("disconnect") || event.GetInt("team") != L4D_TEAM_SPECTATOR || !IsPlaying(event.GetInt("oldteam")))
        return;

    int userId = event.GetInt("userid");
    int client = GetClientOfUserId(userId);

    // Why the player was moved is only known after ChangeClientTeam returns
    if (IsPlayerClient(client) && IsRuleOn())
    {
        g_iWentToSpectatorsTick[client] = GetGameTickCount();
        RequestFrame(WentToSpectators_Frame, userId);
    }
}

void WentToSpectators_Frame(int userId)
{
    int client = GetClientOfUserId(userId);

    if (!IsPlayerClient(client) || g_bSubstituted[client] || GetClientTeam(client) != L4D_TEAM_SPECTATOR)
        return;

    int index = FindParticipant(g_sSteamId[client]);
    if (index == NOT_FOUND)
        return;

    Participant player;
    g_aParticipants.GetArray(index, player);

    if (player.decided || player.kind != Absence_None)
        return;

    float now = GetGameTime();

    // The rates themselves prove nothing: specrates writes its own over them in that same frame
    bool ownSettings = g_iSettingsChangedTick[client] == g_iWentToSpectatorsTick[client];
    bool refusedLerp = ownSettings && HasRefusedLerp(client);
    ConVar rateCountermeasure = FindConVar("rm_countermeasure");

    // ratemonitor registers no library: its setting tells that it is loaded and that it moves a player
    bool refusedRates = ownSettings && rateCountermeasure != null && rateCountermeasure.IntValue == COUNTERMEASURE_SPECTATORS;

    if (now - g_flMovedForBeingAway[client] < CHOICE_LIFETIME)
        StartAbsence(index, Absence_Away);
    else if (now - g_flChoseSpectators[client] < CHOICE_LIFETIME)
        StartAbsence(index, Absence_Spectators);
    else if (refusedLerp || refusedRates)
    {
        LogMessage("%s (%s) was moved to the spectators for the %s of the player's own game", player.name, player.steamId, refusedLerp ? "lerp" : "rates");
        StartAbsence(index, Absence_Spectators);
    }
    else
    {
        LogMessage("%s (%s) was moved to the spectators by someone else and is not expected back", player.name, player.steamId);
        Excuse(index, Absence_Spectators);

        ConVar thirdPersonBlock = FindConVar("l4d_tpsblock_enabled");
        ConVar thirdPersonMove = FindConVar("l4d_tpsblock_action");

        // l4d_thirdpersonshoulderblock tells nobody whom it moves: only the player's own game can say
        if (thirdPersonBlock != null && thirdPersonBlock.BoolValue && thirdPersonMove.BoolValue)
            QueryClientConVar(client, "c_thirdpersonshoulder", ThirdPerson_Answer);
    }
}

// lerpmonitor keeps the last lerp it took from the player: another one is a change it refused. It
// keeps none while it has not seen the player on a team in this map, as right after the map loads
bool HasRefusedLerp(int client)
{
    if (!g_bLerpMonitorIsAvailable)
        return false;

    float lerp = LM_GetStoredLerpTime(client);

    return lerp != NO_STORED_LERP && lerp != LM_GetCurrentLerpTime(client);
}

// The answer comes after the player was excused: with the third person on, the move was the player's own
void ThirdPerson_Answer(QueryCookie cookie, int client, ConVarQueryResult result, const char[] name, const char[] value)
{
    if (result != ConVarQuery_Okay || StrEqual(value, "false") || StrEqual(value, "0"))
        return;

    if (!IsPlayerClient(client) || GetClientTeam(client) != L4D_TEAM_SPECTATOR)
        return;

    int index = FindParticipant(g_sSteamId[client]);
    if (index == NOT_FOUND)
        return;

    Participant player;
    g_aParticipants.GetArray(index, player);

    if (!player.excused || player.kind != Absence_Spectators)
        return;

    LogMessage("%s (%s) was moved to the spectators for the third person of the player's own game", player.name, player.steamId);

    player.decided = false;
    player.excused = false;
    g_aParticipants.SetArray(index, player);

    StartAbsence(index, Absence_Spectators);
}

Action Spectate_Callback(int client, const char[] command, int args)
{
    if (IsPlayerClient(client) && IsPlaying(GetClientTeam(client)))
        g_flChoseSpectators[client] = GetGameTime();

    return Plugin_Continue;
}

Action JoinTeam_Callback(int client, const char[] command, int args)
{
    char team[16];
    GetCmdArg(1, team, sizeof(team));

    if (StringToInt(team) == L4D_TEAM_SPECTATOR || StrEqual(team, "spectator", false))
        Spectate_Callback(client, command, args);

    return Plugin_Continue;
}

public void L4D2Afk_OnMovedToSpectator(int client)
{
    g_flMovedForBeingAway[client] = GetGameTime();
}

void StartAbsence(int index, AbsenceKind kind)
{
    Participant player;
    g_aParticipants.GetArray(index, player);

    int seconds = kind == Absence_ConnectionLost ? g_iSecondsToReturnAfterConnectionLoss : g_iSecondsToReturn;

    player.kind = kind;
    player.leftServer = kind == Absence_Quit || kind == Absence_ConnectionLost;
    player.inServer = !player.leftServer;
    player.leftShort = CountPlayersExcept(player.steamId) < Slots() - 1;
    player.reminded = false;
    player.leftAt = GetTime();
    player.deadline = player.leftAt + seconds;
    player.secondsPlaying = 0;
    player.secondsOut = 0;
    player.secondsFull = 0;
    GetCurrentMap(player.map, sizeof(player.map));

    g_aParticipants.SetArray(index, player);

    LogMessage("%s (%s) left the match (%s)%s and has %d seconds to come back", player.name, player.steamId, g_sKinds[kind], player.leftShort ? ", already with a player missing," : "", seconds);

    if (!g_bApplies || player.leftShort)
        return;

    int minutes = seconds / 60;

    if (kind == Absence_Quit)
        CPrintToChatAll(ABANDON_TAG, "PlayerQuit", player.name, minutes);
    else if (kind == Absence_ConnectionLost)
        CPrintToChatAll(ABANDON_TAG, "PlayerLostConnection", player.name, minutes);
    else
        TellToReturn(player, minutes);
}

// Stays on the list: whoever leaves afterwards leaves a match that was already short
void Excuse(int index, AbsenceKind kind)
{
    Participant player;
    g_aParticipants.GetArray(index, player);

    if (player.kind == Absence_None)
    {
        player.kind = kind;
        player.leftAt = GetTime();
    }

    player.decided = true;
    player.excused = true;
    g_aParticipants.SetArray(index, player);
}

public void L4D2VoteKick_OnKicked(const char[] steamId)
{
    int index = FindParticipant(steamId);
    if (index == NOT_FOUND)
        return;

    LogMessage("%s was kicked by vote and is not expected back", steamId);
    Excuse(index, Absence_Quit);
}

void TellToReturn(Participant player, int minutes)
{
    int client = FindClient(player.steamId);

    // With the teams complete there is no place to go back to
    if (g_bApplies && client != NOT_FOUND && IsClientInGame(client) && !AreTeamsFull())
        CPrintToChat(client, ABANDON_TAG, "ReturnToTheTeam", minutes);
}

/* =============================================================================
 * Who comes back, and who does not
 * ========================================================================== */

Action Tick_Timer(Handle timer)
{
    if (!L4D_HasMapStarted())
        return Plugin_Continue;

    CheckNewMatch();

    if (!IsRuleOn())
    {
        ForgetMatch();
        return Plugin_Continue;
    }

    RemindSpectators();
    FollowPlaces();

    Participant player;

    for (int i = g_aParticipants.Length - 1; i >= 0; i--)
    {
        g_aParticipants.GetArray(i, player);

        if (player.decided)
            continue;

        if (player.kind == Absence_None)
            FollowPresence(i, player);
        else
            FollowAbsence(i, player);
    }

    return Plugin_Continue;
}

// A place is taken after SECONDS_PLAYING_TO_RETURN on the team, as going to the spectators again swaps
// the team for a moment. Whoever takes one in a match has to stay like who started it: a friend who
// sat only to free the player who left would be an escape
void FollowPlaces()
{
    g_bPlacesTaken = AreTeamsFull();

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPlayerClient(client) || !IsPlaying(GetClientTeam(client)))
        {
            g_iSecondsPlaying[client] = 0;
            continue;
        }

        g_iSecondsPlaying[client]++;

        if (g_iSecondsPlaying[client] < SECONDS_PLAYING_TO_RETURN)
            g_bPlacesTaken = false;
    }

    if (!g_bPlacesTaken || !g_bMatch)
        return;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (g_iSecondsPlaying[client] > 0 && Bind(client))
            LogMessage("%N (%s) took a place and counts in the match from now on", client, g_sSteamId[client]);
    }
}

void FollowPresence(int index, Participant player)
{
    int client = FindClient(player.steamId);

    if (client == NOT_FOUND)
    {
        player.secondsOut++;
        g_aParticipants.SetArray(index, player);

        // Nobody saw how the player left, as in the middle of a map change: it is not an abandon
        if (player.secondsOut >= SECONDS_TO_JOIN_A_TEAM)
            Excuse(index, Absence_ConnectionLost);

        return;
    }

    if (player.secondsOut > 0)
    {
        player.secondsOut = 0;
        g_aParticipants.SetArray(index, player);
    }

    // Someone who is in the spectators without having left has no place to go back to
    if (IsClientInGame(client) && !g_bSubstituted[client] && GetClientTeam(client) == L4D_TEAM_SPECTATOR && g_bPlacesTaken)
        g_aParticipants.Erase(index);
}

void FollowAbsence(int index, Participant player)
{
    int now = GetTime();
    int client = FindClient(player.steamId);
    bool inGame = client != NOT_FOUND && IsClientInGame(client);

    if (inGame && player.matchOver)
    {
        g_aParticipants.Erase(index);
        return;
    }

    if (inGame)
    {
        if (IsPlaying(GetClientTeam(client)))
        {
            player.secondsPlaying++;

            // Going to the spectators again swaps the team for a moment
            if (player.secondsPlaying < SECONDS_PLAYING_TO_RETURN)
                g_aParticipants.SetArray(index, player);
            else
                Return(index, player);

            return;
        }

        player.secondsPlaying = 0;

        // Whatever took the player out, the place now belongs to who is in it
        if (g_bPlacesTaken)
        {
            LogMessage("%s (%s) is out of the team and has no place in the match: the teams are complete", player.name, player.steamId);
            g_aParticipants.Erase(index);
            return;
        }

        if (!player.inServer)
        {
            player.inServer = true;

            if (player.deadline < now + SECONDS_TO_JOIN_A_TEAM)
                player.deadline = now + SECONDS_TO_JOIN_A_TEAM;

            TellToReturn(player, RoundToCeil((player.deadline - now) / 60.0));
        }
        else if (!player.reminded && player.deadline - now <= SECONDS_OF_A_REMINDER)
        {
            player.reminded = true;
            TellToReturn(player, 1);
        }
    }
    else
    {
        player.secondsPlaying = 0;
        player.inServer = false;
        player.secondsOut++;

        if (IsServerFull())
            player.secondsFull++;
    }

    g_aParticipants.SetArray(index, player);

    bool loading = client == NOT_FOUND ? IsAnyoneStillUnknown() : !inGame;

    if (now < player.deadline || loading)
        return;

    // Stays on the list: who else left is what tells an abandon from a failure of the server
    player.excused = IsExcused(player);
    player.decided = true;
    g_aParticipants.SetArray(index, player);

    if (player.excused)
        LogMessage("%s (%s) did not come back in time, but is excused (%s, server full for %d of %d seconds)", player.name, player.steamId, player.leftShort ? "left with a player missing" : "left with the teams complete", player.secondsFull, player.secondsOut);
    else
        PushReport(player);
}

void Return(int index, Participant player)
{
    LogMessage("%s (%s) came back to the match", player.name, player.steamId);

    player.kind = Absence_None;
    player.leftServer = false;
    g_aParticipants.SetArray(index, player);
}

bool IsExcused(Participant player)
{
    if (player.leftShort && (player.matchOver || CountPlayersExcept(player.steamId) < Slots() - 1 || IsAnEarlierPlayerOut(player)))
        return true;

    if (player.secondsFull * 2 > player.secondsOut)
        return true;

    return LeftWithTheOthers(player);
}

bool IsAnEarlierPlayerOut(Participant player)
{
    Participant other;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, other);

        if (other.kind == Absence_None || other.leftAt > player.leftAt || StrEqual(other.steamId, player.steamId))
            continue;

        int client = FindClient(other.steamId);

        if (client == NOT_FOUND || !IsClientInGame(client) || !IsPlaying(GetClientTeam(client)))
            return true;
    }

    return false;
}

// Most of the players leaving at once is a failure of the server or an agreement, and a few losing
// the connection at once is a failure of the network: nobody abandoned the others
bool LeftWithTheOthers(Participant player)
{
    int left = 0;
    int lost = 0;

    Participant other;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, other);

        int apart = other.leftAt - player.leftAt;

        if (!other.leftServer || other.kind == Absence_None || apart > SECONDS_OF_A_COLLECTIVE_EXIT || apart < -SECONDS_OF_A_COLLECTIVE_EXIT)
            continue;

        left++;

        if (other.kind == Absence_ConnectionLost)
            lost++;
    }

    return left * 2 > Slots() && left > 2
        || player.kind == Absence_ConnectionLost && lost >= LOST_CONNECTIONS_OF_A_FAILURE;
}

/* =============================================================================
 * Substitutes
 * ========================================================================== */

Action SubstituteCmd(int client, int args)
{
    if (!IsPlayerClient(client))
        return Plugin_Handled;

    if (!IsInTheMatch(client))
    {
        CPrintToChat(client, ABANDON_TAG, "NoMatch");
        return Plugin_Handled;
    }

    int now = GetTime();

    if (now < g_iNextRequest[client])
    {
        CPrintToChat(client, ABANDON_TAG, "WaitToAskAgain");
        return Plugin_Handled;
    }

    g_iNextRequest[client] = now + SECONDS_BETWEEN_REQUESTS;

    int userId = GetClientUserId(client);

    if (g_aRequests.FindValue(userId) == NOT_FOUND)
        g_aRequests.Push(userId);

    g_iNextReminder = now + SECONDS_BETWEEN_SUBSTITUTE_REMINDERS;

    CPrintToChatAll(ABANDON_TAG, "SubstituteWanted", client);

    if (!IsAnyoneSpectating())
        CPrintToChat(client, ABANDON_TAG, "NobodyToSubstitute");

    return Plugin_Handled;
}

Action AcceptCmd(int client, int args)
{
    if (!IsPlayerClient(client))
        return Plugin_Handled;

    if (GetClientTeam(client) != L4D_TEAM_SPECTATOR)
    {
        CPrintToChat(client, ABANDON_TAG, "OnlySpectatorsAccept");
        return Plugin_Handled;
    }

    int leaving = IsRuleOn() ? NextRequest() : NOT_FOUND;

    if (leaving == NOT_FOUND)
    {
        CPrintToChat(client, ABANDON_TAG, "NoRequest");
        return Plugin_Handled;
    }

    if (HasInvalidLerp(client))
    {
        CPrintToChat(client, ABANDON_TAG, "InvalidLerp", LM_GetCurrentLerpTime(client) * 1000.0, g_cvMinLerp.FloatValue * 1000.0, g_cvMaxLerp.FloatValue * 1000.0);
        return Plugin_Handled;
    }

    if (IsControllingTank(leaving))
    {
        CPrintToChat(client, ABANDON_TAG, "WaitForTheTank", leaving);
        return Plugin_Handled;
    }

    int team = GetClientTeam(leaving);

    g_aRequests.Erase(g_aRequests.FindValue(GetClientUserId(leaving)));
    g_bSubstituted[leaving] = true;

    ChangeClientTeam(leaving, L4D_TEAM_SPECTATOR);
    MoveToTeam(client, team);

    DataPack pack;
    CreateDataTimer(SWAP_CHECK_DELAY, Swap_Timer, pack, TIMER_FLAG_NO_MAPCHANGE);
    pack.WriteCell(GetClientUserId(client));
    pack.WriteCell(GetClientUserId(leaving));
    pack.WriteCell(team);
    pack.WriteString(g_sSteamId[leaving]);

    return Plugin_Handled;
}

Action Swap_Timer(Handle timer, DataPack pack)
{
    char steamId[STEAM_ID_LENGTH];

    pack.Reset();
    int client = GetClientOfUserId(pack.ReadCell());
    int leaving = GetClientOfUserId(pack.ReadCell());
    int team = pack.ReadCell();
    pack.ReadString(steamId, sizeof(steamId));

    bool entered = IsPlayerClient(client) && IsPlaying(GetClientTeam(client));

    if (!entered && leaving > 0)
    {
        g_bSubstituted[leaving] = false;
        MoveToTeam(leaving, team);
        CPrintToChat(leaving, ABANDON_TAG, "SubstituteFailed");
        return Plugin_Stop;
    }

    int index = FindParticipant(steamId);

    if (index != NOT_FOUND)
        g_aParticipants.Erase(index);

    if (leaving > 0)
        g_bSubstituted[leaving] = false;

    if (!entered)
        return Plugin_Stop;

    if (g_bMatch)
        Bind(client);

    if (leaving > 0)
        CPrintToChatAll(ABANDON_TAG, "SubstituteEntered", client, leaving);

    return Plugin_Stop;
}

int NextRequest()
{
    while (g_aRequests.Length > 0)
    {
        int client = GetClientOfUserId(g_aRequests.Get(0));

        if (IsPlayerClient(client) && IsPlaying(GetClientTeam(client)))
            return client;

        g_aRequests.Erase(0);
    }

    return NOT_FOUND;
}

void RemindSpectators()
{
    int now = GetTime();

    if (now < g_iNextReminder || g_aRequests.Length == 0)
        return;

    g_iNextReminder = now + SECONDS_BETWEEN_SUBSTITUTE_REMINDERS;

    int leaving = NextRequest();
    if (leaving == NOT_FOUND)
        return;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && GetClientTeam(client) == L4D_TEAM_SPECTATOR)
            CPrintToChat(client, ABANDON_TAG, "SubstituteWanted", leaving);
    }
}

void MoveToTeam(int client, int team)
{
    if (CountPlayers(team) >= TeamSize())
        return;

    if (team == L4D_TEAM_SURVIVOR)
        FakeClientCommand(client, "jointeam 2");
    else
        ChangeClientTeam(client, team);
}

/* =============================================================================
 * Vote to end the match
 * ========================================================================== */

Action EndMatchCmd(int client, int args)
{
    if (!IsPlayerClient(client))
        return Plugin_Handled;

    if (!g_bMatch || !IsRuleOn())
    {
        CPrintToChat(client, ABANDON_TAG, "NoMatch");
        return Plugin_Handled;
    }

    if (!IsPlaying(GetClientTeam(client)))
    {
        CPrintToChat(client, ABANDON_TAG, "OnlyPlayersVote");
        return Plugin_Handled;
    }

    bool alreadyVoted = g_bVotedToEnd[client];
    g_bVotedToEnd[client] = true;

    int votes = 0;
    int players = 0;

    for (int voter = 1; voter <= MaxClients; voter++)
    {
        if (!IsPlayerClient(voter) || !IsPlaying(GetClientTeam(voter)))
            continue;

        players++;

        if (g_bVotedToEnd[voter])
            votes++;
    }

    int needed = RoundToCeil(players * g_iEndMatchPercentage / 100.0);

    if (votes < needed)
    {
        if (alreadyVoted)
            CPrintToChat(client, ABANDON_TAG, "AlreadyVoted", votes, needed);
        else
            CPrintToChatAll(ABANDON_TAG, "EndMatchVote", client, votes, needed);

        return Plugin_Handled;
    }

    LogMessage("The match was ended by vote (%d of %d players)", votes, players);

    EndMatch(false);
    g_bReleased = true;

    CPrintToChatAll(ABANDON_TAG, "MatchEnded");

    return Plugin_Handled;
}

/* =============================================================================
 * L4D2 PlayStats Hub
 * ========================================================================== */

void LoadSettings()
{
    HTTPRequest request = PlayStatsHub_CreateShortRequest(SETTINGS_PATH);

    if (request == null)
        g_bActive = false;
    else
        request.Get(Settings_Response);
}

void Settings_Response(HTTPResponse response, any value)
{
    if (response.Status == HTTPStatus_NotFound)
    {
        g_bAnswered = true;
        g_bActive = false;
        return;
    }

    if (response.Status != HTTPStatus_OK || !PlayStatsHub_HasJson(response))
    {
        LogError("The site did not send the settings of the abandons (HTTP %d); %s", response.Status, g_bActive ? "the last ones stay" : "nothing is watched until it does");
        return;
    }

    JSONObject settings = view_as<JSONObject>(response.Data);

    int minutesToReturn = settings.GetInt("minutesToReturn");
    int minutesToReturnAfterConnectionLoss = settings.GetInt("minutesToReturnAfterConnectionLoss");
    int endMatchPercentage = settings.GetInt("endMatchPercentage");

    // No time to come back would make every absence an abandon, and a minority could end the match
    if (minutesToReturn < 1 || minutesToReturnAfterConnectionLoss < 1 || endMatchPercentage < SMALLEST_END_MATCH_PERCENTAGE || endMatchPercentage > 100)
    {
        LogError("The site sent settings of the abandons that cannot be used (%d and %d minutes to come back, %d%% to end the match); %s", minutesToReturn, minutesToReturnAfterConnectionLoss, endMatchPercentage, g_bActive ? "the last ones stay" : "nothing is watched until it sends others");
        return;
    }

    g_bAnswered = true;
    g_bActive = true;
    g_bApplies = settings.GetBool("applies");
    g_iSecondsToReturn = minutesToReturn * 60;
    g_iSecondsToReturnAfterConnectionLoss = minutesToReturnAfterConnectionLoss * 60;
    g_iEndMatchPercentage = endMatchPercentage;
}

void PushReport(Participant player)
{
    Report report;

    strcopy(report.steamId, sizeof(report.steamId), player.steamId);
    strcopy(report.name, sizeof(report.name), player.name);
    strcopy(report.map, sizeof(report.map), player.map);
    report.kind = player.kind;
    report.leftAt = player.leftAt;

    g_aReports.PushArray(report);

    LogMessage("%s (%s) did not come back in time (%s)", player.name, player.steamId, g_sKinds[player.kind]);

    SendNextReport();
}

void SendNextReport()
{
    if (g_bSending || g_aReports.Length == 0)
        return;

    HTTPRequest request = PlayStatsHub_CreateShortRequest(REPORT_PATH);
    if (request == null)
        return;

    Report report;
    g_aReports.GetArray(0, report);

    JSONObject body = new JSONObject();

    body.SetString("communityId", report.steamId);
    body.SetString("name", report.name);
    body.SetString("map", report.map);
    body.SetString("kind", g_sKinds[report.kind]);
    body.SetInt("secondsAgo", GetTime() - report.leftAt);

    g_bSending = true;
    request.Post(body, Report_Response);

    delete body;
}

void Report_Response(HTTPResponse response, any value)
{
    g_bSending = false;

    HTTPStatus status = response.Status;

    if (status == HTTPStatus_Invalid || status == HTTPStatus_RequestTimeout || status == HTTPStatus_TooManyRequests || status >= HTTPStatus_InternalServerError)
    {
        if (!g_bFailing)
            LogError("The site did not answer an abandon (HTTP %d); it is sent again every %.0f seconds", status, RETRY_INTERVAL);

        g_bFailing = true;
        return;
    }

    g_bFailing = false;

    if (g_aReports.Length == 0)
        return;

    Report report;
    g_aReports.GetArray(0, report);
    g_aReports.Erase(0);

    if (status == HTTPStatus_OK && PlayStatsHub_HasJson(response))
        ShowAnswer(report, view_as<JSONObject>(response.Data));
    else
        LogError("The site refused the abandon of %s (HTTP %d)", report.steamId, status);

    SendNextReport();
}

void ShowAnswer(Report report, JSONObject answer)
{
    char outcome[OUTCOME_LENGTH];
    answer.GetString("outcome", outcome, sizeof(outcome));

    int points = answer.GetInt("points");
    int hours = answer.GetInt("banInHours");

    LogMessage("Abandon of %s (%s): %s, %d points, %d hours", report.name, report.steamId, outcome, points, hours);

    if (!StrEqual(outcome, "Applied"))
        return;

    char duration[DURATION_LENGTH];

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsClientInGame(client) || IsFakeClient(client))
            continue;

        FormatDuration(client, hours, duration, sizeof(duration));

        if (hours > 0)
            CPrintToChat(client, ABANDON_TAG, "PlayerBanned", report.name, points, duration);
        else
            CPrintToChat(client, ABANDON_TAG, "PlayerPunished", report.name, points);
    }

    int punished = FindClient(report.steamId);

    if (hours == 0 || punished == NOT_FOUND)
        return;

    FormatDuration(punished, hours, duration, sizeof(duration));
    KickClient(punished, "%T", "KickReason", punished, points, duration);
}

void FormatDuration(int client, int hours, char[] buffer, int maxlength)
{
    if (hours == 24)
        FormatEx(buffer, maxlength, "%T", "OneDay", client);
    else if (hours % 24 == 0)
        FormatEx(buffer, maxlength, "%T", "Days", client, hours / 24);
    else
        FormatEx(buffer, maxlength, "%T", "Hours", client, hours);
}

Action Retry_Timer(Handle timer)
{
    SendNextReport();

    return Plugin_Continue;
}

/* =============================================================================
 * The server restarts when the last player leaves, and the plugins are loaded again when the
 * configuration changes: who still had to come back is kept in a file
 * ========================================================================== */

void SavePending()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), PENDING_FILE);

    File file = null;

    Report report;

    for (int i = 0; i < g_aReports.Length; i++)
    {
        g_aReports.GetArray(i, report);

        if (file == null)
            file = OpenFile(path, "w");

        if (file == null)
            return;

        file.WriteLine("%s %d %d %d %s %s", report.steamId, report.kind, report.leftAt, 0, report.map, report.name);
    }

    Participant player;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, player);

        if (player.kind == Absence_None || player.kind == Absence_ConnectionLost || player.decided || !player.leftServer || IsExcused(player))
            continue;

        if (file == null)
            file = OpenFile(path, "w");

        if (file == null)
            return;

        file.WriteLine("%s %d %d %d %s %s", player.steamId, player.kind, player.leftAt, player.deadline, player.map, player.name);
    }

    delete file;
}

void LoadPending()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), PENDING_FILE);

    File file = OpenFile(path, "r");
    if (file == null)
        return;

    char line[512];
    char value[16];
    int now = GetTime();
    int secondsDown = now - GetFileTime(path, FileTime_LastChange);

    while (file.ReadLine(line, sizeof(line)))
    {
        TrimString(line);

        Participant player;

        int position = BreakString(line, player.steamId, sizeof(player.steamId));
        if (position == NOT_FOUND)
            continue;

        int numbers[3];

        for (int i = 0; i < sizeof(numbers) && position != NOT_FOUND; i++)
        {
            int next = BreakString(line[position], value, sizeof(value));
            numbers[i] = StringToInt(value);
            position = next == NOT_FOUND ? NOT_FOUND : position + next;
        }

        if (position == NOT_FOUND || now - numbers[1] > PENDING_LIFETIME)
            continue;

        // A kind without a name cannot be sent, and would hold every abandon behind it
        if (numbers[0] < view_as<int>(Absence_Quit) || numbers[0] > view_as<int>(Absence_ConnectionLost))
            continue;

        int name = BreakString(line[position], player.map, sizeof(player.map));
        if (name != NOT_FOUND)
            strcopy(player.name, sizeof(player.name), line[position + name]);

        player.kind = view_as<AbsenceKind>(numbers[0]);
        player.leftAt = numbers[1];
        player.deadline = numbers[2];
        player.leftServer = true;
        player.matchOver = true;

        if (player.deadline == 0)
        {
            PushReport(player);
            continue;
        }

        // With the server down there was nowhere to come back to
        player.deadline += secondsDown;
        g_aParticipants.PushArray(player);
    }

    delete file;
    DeleteFile(path);
}

void DeletePending()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), PENDING_FILE);

    if (FileExists(path))
        DeleteFile(path);
}

/* =============================================================================
 * Helpers
 * ========================================================================== */

bool IsRuleOn()
{
    ConVar championshipGame = FindConVar(CHAMPIONSHIP_GAME_CVAR);

    return g_bActive && (championshipGame == null || !championshipGame.BoolValue);
}

bool IsInTheMatch(int client)
{
    return g_bMatch && IsRuleOn() && IsPlaying(GetClientTeam(client)) && FindParticipant(g_sSteamId[client]) != NOT_FOUND;
}

int FindParticipant(const char[] steamId)
{
    Participant player;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, player);

        if (StrEqual(player.steamId, steamId))
            return i;
    }

    return NOT_FOUND;
}

int FindClient(const char[] steamId)
{
    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsClientConnected(client) && StrEqual(g_sSteamId[client], steamId))
            return client;
    }

    return NOT_FOUND;
}

// While a map loads, who has to stay in the match and is still connecting keeps the place
int CountPlayersExcept(const char[] steamId)
{
    int count = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && IsPlaying(GetClientTeam(client)) && !StrEqual(g_sSteamId[client], steamId))
            count++;
    }

    Participant player;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, player);

        if (player.kind != Absence_None || StrEqual(player.steamId, steamId))
            continue;

        int client = FindClient(player.steamId);

        if (client == NOT_FOUND || !IsClientInGame(client))
            count++;
    }

    return count;
}

int CountPlayers(int team)
{
    int count = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerClient(client) && GetClientTeam(client) == team)
            count++;
    }

    return count;
}

bool AreTeamsFull()
{
    int teamSize = TeamSize();

    return CountPlayers(L4D_TEAM_SURVIVOR) >= teamSize && CountPlayers(L4D_TEAM_INFECTED) >= teamSize;
}

bool IsAnyoneSpectating()
{
    return CountPlayers(L4D_TEAM_SPECTATOR) > 0;
}

bool IsAnyoneElseConnected(int leaving)
{
    for (int client = 1; client <= MaxClients; client++)
    {
        if (client != leaving && IsClientConnected(client) && !IsFakeClient(client))
            return true;
    }

    return false;
}

// Whoever is connecting and was not told apart yet may be the one who is expected back
bool IsAnyoneStillUnknown()
{
    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsClientConnected(client) && !IsClientInGame(client) && !IsFakeClient(client) && g_sSteamId[client][0] == '\0')
            return true;
    }

    return false;
}

bool IsServerFull()
{
    ConVar maxPlayers = FindConVar("sv_maxplayers");
    int slots = maxPlayers != null && maxPlayers.IntValue > 0 ? maxPlayers.IntValue : GetMaxHumanPlayers();
    int connected = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsClientConnected(client) && !IsFakeClient(client))
            connected++;
    }

    return connected >= slots;
}

bool HasInvalidLerp(int client)
{
    if (!g_bLerpMonitorIsAvailable || g_cvMinLerp == null || g_cvMaxLerp == null)
        return false;

    float lerp = LM_GetCurrentLerpTime(client);

    return lerp < g_cvMinLerp.FloatValue || lerp > g_cvMaxLerp.FloatValue;
}

bool IsControllingTank(int client)
{
    return GetClientTeam(client) == L4D_TEAM_INFECTED
        && IsPlayerAlive(client)
        && GetEntProp(client, Prop_Send, "m_zombieClass") == view_as<int>(L4D2ZombieClass_Tank);
}

bool IsPlaying(int team)
{
    return team == L4D_TEAM_SURVIVOR || team == L4D_TEAM_INFECTED;
}

bool IsPlayerClient(int client)
{
    if (client < 1 || client > MaxClients || !IsClientInGame(client) || IsFakeClient(client))
        return false;

    return !g_bBroadcastAccountsIsAvailable || !L4D2Broadcast_IsBroadcastAccount(client);
}

int Slots()
{
    return TeamSize() * 2;
}

int TeamSize()
{
    ConVar survivorLimit = FindConVar("survivor_limit");

    return survivorLimit.IntValue;
}

Action StatusCmd(int args)
{
    int now = GetTime();

    PrintToServer("Rule: %s, %s. Match: %s. %d abandons waiting for the site", g_bActive ? "on" : "off", g_bApplies ? "punishing" : "only recording", g_bMatch ? "in progress" : "none", g_aReports.Length);

    Participant player;

    for (int i = 0; i < g_aParticipants.Length; i++)
    {
        g_aParticipants.GetArray(i, player);

        if (player.kind == Absence_None)
            PrintToServer("%s %s: in the match", player.steamId, player.name);
        else if (player.decided)
            PrintToServer("%s %s: %s (%s)", player.steamId, player.name, player.excused ? "excused" : "abandoned", g_sKinds[player.kind]);
        else
            PrintToServer("%s %s: out (%s), %d s to come back%s%s", player.steamId, player.name, g_sKinds[player.kind], player.deadline - now, player.leftShort ? ", left with a player missing" : "", player.matchOver ? ", the match is over" : "");
    }

    return Plugin_Handled;
}
