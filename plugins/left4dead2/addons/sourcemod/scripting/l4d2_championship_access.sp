#pragma semicolon 1
#pragma newdecls required

#include <sourcemod>
#include <sdktools>
#include <left4dhooks>
#include <colors>
#include <l4d2_playstats_hub>

#define ACCESS_PATH "/api/championship-access"
#define STATUS_COMMAND "sm_championship_access_status"
#define GAME_CVAR "l4d2_championship_game"
#define SYNC_INTERVAL 30.0
#define COMMUNITY_ID_LENGTH 32
#define NAME_LENGTH 128
#define KICK_LENGTH 256
#define KEEP_WITHOUT_ANSWER 600.0 // how long the last answer of the site still counts after it stops answering
#define MAP_LENGTH 64
#define MAP_CHANGE_DELAY 10
#define MAP_SETTLE_TIME 15.0 // counted with the engine clock: the game clock stands still while the server is empty

public Plugin myinfo =
{
    name        = "L4D2 - Championship access",
    author      = "Altair Sossai",
    description = "Keeps the server of a championship game for the players of both teams and the staff of the championship, as L4D2 PlayStats Hub says",
    version     = "1.1.2",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

ConVar g_cvGame;

bool g_bActive,
     g_bInterrupted,
     g_bUnanswered,
     g_bPending;

char g_sChampionship[NAME_LENGTH],
     g_sFirstMap[MAP_LENGTH];

int g_iSeries,
    g_iPreparedSeries;

float g_fMapStart,
      g_fAnsweredAt;

StringMap g_hAllowed;

Handle g_hMapTimer;

public void OnPluginStart()
{
    LoadTranslations("l4d2_championship_access.phrases");

    PlayStatsHub_CreateConVars();

    g_cvGame = CreateConVar(GAME_CVAR, "0", "Set by l4d2_championship_access to 1 while the server is kept for a championship game, for the other plugins to read. Do not change it", FCVAR_DONTRECORD, true, 0.0, true, 1.0);
    g_cvGame.SetBool(false);

    g_hAllowed = new StringMap();

    HookEvent("player_disconnect", Event_PlayerDisconnect, EventHookMode_Pre);

    RegServerCmd(STATUS_COMMAND, Command_Status, "Prints whether the server is kept for a championship game and how many players may join it");

    CreateTimer(SYNC_INTERVAL, Sync_Timer, _, TIMER_REPEAT);
}

public void OnPluginEnd()
{
    g_cvGame.SetBool(false);
}

public void OnMapStart()
{
    g_bInterrupted = false;
    g_hMapTimer = null;
    g_fMapStart = GetEngineTime();
}

public void OnConfigsExecuted()
{
    Sync();
}

public void OnClientAuthorized(int client, const char[] auth)
{
    if (g_bActive && !IsFakeClient(client) && !IsAllowed(client))
        Sync();
}

Action Event_PlayerDisconnect(Event event, const char[] name, bool dontBroadcast)
{
    int client = GetClientOfUserId(event.GetInt("userid"));

    if (g_bActive && client > 0 && !IsFakeClient(client) && !IsAllowed(client))
        event.BroadcastDisabled = true;

    return Plugin_Continue;
}

Action Sync_Timer(Handle timer)
{
    Sync();

    return Plugin_Continue;
}

Action Command_Status(int args)
{
    if (!g_bActive)
    {
        PrintToServer("The server is open to everyone: no championship game holds it.");
        return Plugin_Handled;
    }

    PrintToServer("The server is kept for a game of %s: %d players of the teams and the staff may join it.", g_sChampionship, g_hAllowed.Size);

    if (g_sFirstMap[0] != '\0')
        PrintToServer("The first game starts on %s.", g_sFirstMap);

    return Plugin_Handled;
}

void Sync()
{
    if (g_bPending)
        return;

    HTTPRequest request = PlayStatsHub_CreateShortRequest(ACCESS_PATH);
    if (request == null)
    {
        KeepLastAnswer(0);
        return;
    }

    g_bPending = true;
    request.Get(Access_Response);
}

void Access_Response(HTTPResponse response, any value)
{
    g_bPending = false;

    JSONObject result = response.Status == HTTPStatus_OK && PlayStatsHub_HasJson(response) ? view_as<JSONObject>(response.Data) : null;
    if (result == null || !result.HasKey("active"))
    {
        KeepLastAnswer(view_as<int>(response.Status));
        return;
    }

    if (!result.GetBool("active"))
    {
        Open();
        return;
    }

    if (!result.HasKey("players"))
    {
        KeepLastAnswer(view_as<int>(response.Status));
        return;
    }

    if (g_bUnanswered)
        LogMessage("The site answers again");

    g_bUnanswered = false;
    g_fAnsweredAt = GetEngineTime();

    g_hAllowed.Clear();

    JSONArray players = view_as<JSONArray>(result.Get("players"));
    char communityId[COMMUNITY_ID_LENGTH];

    for (int i = 0; i < players.Length; i++)
    {
        players.GetString(i, communityId, sizeof(communityId));
        g_hAllowed.SetValue(communityId, true);
    }

    delete players;

    if (!g_bActive)
    {
        result.GetString("championship", g_sChampionship, sizeof(g_sChampionship));
        LogMessage("The server is kept for a game of %s", g_sChampionship);
    }

    g_bActive = true;
    g_cvGame.SetBool(true);

    ReadFirstMap(result);
    KickOutsiders();
    PrepareFirstMap();
}

// A short failure of the site must not open the server in the middle of the game.
void KeepLastAnswer(int status)
{
    if (!g_bActive || GetEngineTime() - g_fAnsweredAt >= KEEP_WITHOUT_ANSWER)
    {
        Open();
        return;
    }

    if (!g_bUnanswered)
        LogMessage("The site did not answer (HTTP status %d): the server stays kept for a game of %s for up to %d minutes", status, g_sChampionship, RoundToFloor(KEEP_WITHOUT_ANSWER / 60.0));

    g_bUnanswered = true;

    KickOutsiders();
}

void ReadFirstMap(JSONObject result)
{
    g_iSeries = result.HasKey("series") ? result.GetInt("series") : 0;
    g_sFirstMap[0] = '\0';

    if (result.HasKey("firstMap"))
        result.GetString("firstMap", g_sFirstMap, sizeof(g_sFirstMap));
}

void PrepareFirstMap()
{
    if (g_sFirstMap[0] == '\0' || g_iSeries == g_iPreparedSeries || g_hMapTimer != null || GetEngineTime() - g_fMapStart < MAP_SETTLE_TIME)
        return;

    if (!IsMapValid(g_sFirstMap))
    {
        LogError("The map %s of the first game of %s is not on the server", g_sFirstMap, g_sChampionship);
        g_iPreparedSeries = g_iSeries;
        return;
    }

    if (!g_bInterrupted && IsReady())
    {
        LogMessage("The map stays as it is for the first game of %s", g_sChampionship);
        g_iPreparedSeries = g_iSeries;
        return;
    }

    LogMessage("Changing the map to %s for the first game of %s", g_sFirstMap, g_sChampionship);
    CPrintToChatAll("%t %t", "Tag", "FirstMap", g_sFirstMap, MAP_CHANGE_DELAY);
    g_hMapTimer = CreateTimer(float(MAP_CHANGE_DELAY), ChangeMap_Timer, _, TIMER_FLAG_NO_MAPCHANGE);
}

bool IsReady()
{
    if (HasGameStarted())
        return HasPlayersInTheTeams();

    char map[MAP_LENGTH];
    GetCurrentMap(map, sizeof(map));

    return StrEqual(map, g_sFirstMap, false);
}

bool HasGameStarted()
{
    return L4D_HasAnySurvivorLeftSafeArea()
        || GameRules_GetProp("m_bInSecondHalfOfRound") != 0
        || L4D2Direct_GetVSCampaignScore(0) != 0
        || L4D2Direct_GetVSCampaignScore(1) != 0;
}

bool HasPlayersInTheTeams()
{
    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlaying(client))
            return true;
    }

    return false;
}

bool IsPlaying(int client)
{
    return IsClientInGame(client) && !IsFakeClient(client) && GetClientTeam(client) > L4D_TEAM_SPECTATOR;
}

Action ChangeMap_Timer(Handle timer)
{
    g_hMapTimer = null;

    if (!g_bActive || g_sFirstMap[0] == '\0')
        return Plugin_Stop;

    g_iPreparedSeries = g_iSeries;
    ForceChangeLevel(g_sFirstMap, "Championship game");

    return Plugin_Stop;
}

void Open()
{
    if (g_bActive)
        LogMessage("The server is open to everyone again");

    g_bActive = false;
    g_bUnanswered = false;
    g_cvGame.SetBool(false);
    g_iSeries = 0;
    g_sFirstMap[0] = '\0';
    g_sChampionship[0] = '\0';
    g_hAllowed.Clear();
}

void KickOutsiders()
{
    char message[KICK_LENGTH];

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsClientConnected(client) || IsFakeClient(client) || IsClientSourceTV(client) || !IsClientAuthorized(client) || IsClientInKickQueue(client))
            continue;

        if (IsAllowed(client))
            continue;

        if (IsPlaying(client))
            g_bInterrupted = true;

        FormatEx(message, sizeof(message), "%T", "ReservedServer", client);
        LogMessage("Kicked %L: the server is kept for a game of %s", client, g_sChampionship);
        KickClient(client, "%s", message);
    }
}

bool IsAllowed(int client)
{
    char communityId[COMMUNITY_ID_LENGTH];
    if (!GetClientAuthId(client, AuthId_SteamID64, communityId, sizeof(communityId)))
        return true;

    bool allowed;

    return g_hAllowed.GetValue(communityId, allowed);
}
