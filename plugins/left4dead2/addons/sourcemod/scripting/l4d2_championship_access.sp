#pragma semicolon 1
#pragma newdecls required

#include <sourcemod>
#include <l4d2_playstats_hub>

#define ACCESS_PATH "/api/championship-access"
#define STATUS_COMMAND "sm_championship_access_status"
#define SYNC_INTERVAL 30.0
#define COMMUNITY_ID_LENGTH 32
#define NAME_LENGTH 128
#define KICK_LENGTH 256

public Plugin myinfo =
{
    name        = "L4D2 - Championship access",
    author      = "Altair Sossai",
    description = "Keeps the server of a championship game for the players of both teams and the staff of the championship, as L4D2 PlayStats Hub says",
    version     = "1.0.0",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

bool g_bActive;
char g_sChampionship[NAME_LENGTH];
StringMap g_hAllowed;

public void OnPluginStart()
{
    LoadTranslations("l4d2_championship_access.phrases");

    PlayStatsHub_CreateConVars();

    g_hAllowed = new StringMap();

    RegServerCmd(STATUS_COMMAND, Command_Status, "Prints whether the server is kept for a championship game and how many players may join it");

    CreateTimer(SYNC_INTERVAL, Sync_Timer, _, TIMER_REPEAT);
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

    return Plugin_Handled;
}

void Sync()
{
    HTTPRequest request = PlayStatsHub_CreateRequest(ACCESS_PATH);
    if (request == null)
    {
        Open();
        return;
    }

    request.Get(Access_Response);
}

void Access_Response(HTTPResponse response, any value)
{
    if (response.Status != HTTPStatus_OK || !PlayStatsHub_HasJson(response))
    {
        Open();
        return;
    }

    JSONObject result = view_as<JSONObject>(response.Data);
    if (result == null || !result.GetBool("active"))
    {
        Open();
        return;
    }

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

    KickOutsiders();
}

void Open()
{
    if (g_bActive)
        LogMessage("The server is open to everyone again");

    g_bActive = false;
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
