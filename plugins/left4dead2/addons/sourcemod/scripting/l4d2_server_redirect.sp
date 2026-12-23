#pragma semicolon 1
#pragma newdecls required

#include <sourcemod>
#include <colors>
#undef REQUIRE_PLUGIN
#include <l4d2_broadcast_accounts>
#define REQUIRE_PLUGIN
#include <l4d2_playstats_hub>

#define SERVERS_PATH "/api/servers"
#define BROADCAST_ACCOUNTS_LIBRARY "l4d2_broadcast_accounts"
#define ONLINE_STATE "Online"
#define OFFLINE_STATE "Offline"
#define TOKEN_SEPARATOR ':'
#define SURVIVOR_LIMIT_CVAR "survivor_limit"
#define INFECTED_LIMIT_CVAR "z_max_player_zombies"
#define TEAM_SPECTATOR 1
#define TEAM_SURVIVOR 2
#define TEAM_INFECTED 3
#define TEAMS_PER_MATCH 2
#define DEFAULT_TEAM_SIZE 4
#define HTTP_CONNECT_TIMEOUT 3
#define HTTP_TIMEOUT 5
#define STATE_LENGTH 32
#define ADDRESS_LENGTH 128
#define ACCOUNT_LENGTH 16

public Plugin myinfo =
{
    name        = "L4D2 - Server Redirect",
    author      = "Altair Sossai",
    description = "Tells the spectators of a full server about another server of L4D2 PlayStats Hub where they can play",
    version     = "1.3.0",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

ConVar
    g_hEnabled,
    g_hInterval,
    g_hMinSpectators;

Handle g_hTimer = null;

StringMap g_hNotified = null;

bool
    g_bRequestPending = false,
    g_bBroadcastAccountsIsAvailable = false;

public void OnAllPluginsLoaded()
{
    g_bBroadcastAccountsIsAvailable = LibraryExists(BROADCAST_ACCOUNTS_LIBRARY);
}

public void OnLibraryAdded(const char[] name)
{
    if (StrEqual(name, BROADCAST_ACCOUNTS_LIBRARY))
        g_bBroadcastAccountsIsAvailable = true;
}

public void OnLibraryRemoved(const char[] name)
{
    if (StrEqual(name, BROADCAST_ACCOUNTS_LIBRARY))
        g_bBroadcastAccountsIsAvailable = false;
}

public void OnPluginStart()
{
    LoadTranslations("l4d2_server_redirect.phrases");

    g_hNotified = new StringMap();

    PlayStatsHub_CreateConVars();

    g_hEnabled = CreateConVar("l4d2_redirect_enabled", "1", "Tells the spectators of a full server about another server of the site where they can play", FCVAR_NOTIFY, true, 0.0, true, 1.0);
    g_hInterval = CreateConVar("l4d2_redirect_interval", "120", "Seconds between two checks of the teams and the spectators", FCVAR_NOTIFY, true, 30.0);
    g_hMinSpectators = CreateConVar("l4d2_redirect_min_spectators", "4", "Spectators needed, with both teams complete, to show another server", FCVAR_NOTIFY, true, 1.0);

    g_hInterval.AddChangeHook(Interval_Changed);

    StartTimer();
}

void Interval_Changed(ConVar convar, const char[] oldValue, const char[] newValue)
{
    StartTimer();
}

void StartTimer()
{
    delete g_hTimer;

    g_hTimer = CreateTimer(g_hInterval.FloatValue, Check_Timer, _, TIMER_REPEAT);
}

Action Check_Timer(Handle timer)
{
    if (g_bRequestPending || !ShouldRedirect() || !HasPendingSpectator())
        return Plugin_Continue;

    HTTPRequest request = PlayStatsHub_CreateRequest(SERVERS_PATH);
    if (request == null)
        return Plugin_Continue;

    request.ConnectTimeout = HTTP_CONNECT_TIMEOUT;
    request.Timeout = HTTP_TIMEOUT;

    g_bRequestPending = true;
    request.Get(Servers_Response);

    return Plugin_Continue;
}

void Servers_Response(HTTPResponse response, any value)
{
    g_bRequestPending = false;

    if (response.Status != HTTPStatus_OK || !PlayStatsHub_HasJson(response) || !ShouldRedirect())
        return;

    JSONArray servers = view_as<JSONArray>(response.Data);
    if (servers == null)
        return;

    char ownId[PLAYSTATS_HUB_SERVER_ID_LENGTH];
    GetOwnServerId(ownId, sizeof(ownId));

    char bestName[PLAYSTATS_HUB_NAME_LENGTH];
    char bestAddress[ADDRESS_LENGTH];
    int bestPlayers = 0;
    int bestFree = 0;

    char publicId[PLAYSTATS_HUB_SERVER_ID_LENGTH];
    char name[PLAYSTATS_HUB_NAME_LENGTH];
    char address[ADDRESS_LENGTH];
    char state[STATE_LENGTH];

    for (int i = 0; i < servers.Length; i++)
    {
        JSONObject server = view_as<JSONObject>(servers.Get(i));

        bool candidate = ReadString(server, "publicId", publicId, sizeof(publicId))
            && !StrEqual(publicId, ownId)
            && ReadString(server, "address", address, sizeof(address))
            && ReadString(server, "state", state, sizeof(state))
            && (StrEqual(state, ONLINE_STATE) || StrEqual(state, OFFLINE_STATE));

        if (candidate)
        {
            int players = ReadInt(server, "players");
            int freeSlots = TEAMS_PER_MATCH * GetTeamSize(server) - players;

            if (freeSlots > bestFree)
            {
                bestFree = freeSlots;
                bestPlayers = players;
                strcopy(bestAddress, sizeof(bestAddress), address);

                if (!ReadString(server, "name", name, sizeof(name)))
                    strcopy(name, sizeof(name), publicId);

                strcopy(bestName, sizeof(bestName), name);
            }
        }

        delete server;
    }

    if (bestFree <= 0)
        return;

    ShowServer(bestName, bestAddress, bestPlayers);
}

void ShowServer(const char[] name, const char[] address, int players)
{
    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsPendingSpectator(client))
            continue;

        MarkNotified(client);

        if (players <= 0)
            CPrintToChat(client, "%T %T", "Tag", client, "ServerEmpty", client, name);
        else if (players == 1)
            CPrintToChat(client, "%T %T", "Tag", client, "ServerOnePlayer", client, name);
        else
            CPrintToChat(client, "%T %T", "Tag", client, "ServerPlayers", client, name, players);

        CPrintToChat(client, "%T", "Connect", client, address);
    }
}

bool HasPendingSpectator()
{
    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPendingSpectator(client))
            return true;
    }

    return false;
}

bool IsPendingSpectator(int client)
{
    if (!IsPlayerInTeam(client, TEAM_SPECTATOR))
        return false;

    char account[ACCOUNT_LENGTH];
    if (!GetAccountKey(client, account, sizeof(account)))
        return false;

    bool notified;

    return !g_hNotified.GetValue(account, notified);
}

void MarkNotified(int client)
{
    char account[ACCOUNT_LENGTH];
    if (GetAccountKey(client, account, sizeof(account)))
        g_hNotified.SetValue(account, true);
}

bool GetAccountKey(int client, char[] account, int maxlength)
{
    int accountId = GetSteamAccountID(client);
    if (accountId <= 0)
        return false;

    IntToString(accountId, account, maxlength);

    return true;
}

bool ShouldRedirect()
{
    if (!g_hEnabled.BoolValue || !PlayStatsHub_IsConfigured())
        return false;

    int survivorLimit = GetLimit(SURVIVOR_LIMIT_CVAR);
    int infectedLimit = GetLimit(INFECTED_LIMIT_CVAR);
    if (survivorLimit <= 0 || infectedLimit <= 0)
        return false;

    return CountPlayers(TEAM_SURVIVOR) >= survivorLimit
        && CountPlayers(TEAM_INFECTED) >= infectedLimit
        && CountPlayers(TEAM_SPECTATOR) >= g_hMinSpectators.IntValue;
}

int GetLimit(const char[] name)
{
    ConVar limit = FindConVar(name);

    return limit == null ? 0 : limit.IntValue;
}

int CountPlayers(int team)
{
    int count = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsPlayerInTeam(client, team))
            count++;
    }

    return count;
}

bool IsPlayerInTeam(int client, int team)
{
    if (!IsClientInGame(client) || IsFakeClient(client) || GetClientTeam(client) != team)
        return false;

    return !g_bBroadcastAccountsIsAvailable || !L4D2Broadcast_IsBroadcastAccount(client);
}

void GetOwnServerId(char[] serverId, int maxlength)
{
    PlayStatsHub_GetServerId(serverId, maxlength);
    if (serverId[0] != '\0')
        return;

    char token[PLAYSTATS_HUB_TOKEN_LENGTH];
    if (!PlayStatsHub_GetToken(token, sizeof(token)))
        return;

    int separator = FindCharInString(token, TOKEN_SEPARATOR);
    if (separator != -1)
        token[separator] = '\0';

    strcopy(serverId, maxlength, token);
    TrimString(serverId);
}

int GetTeamSize(JSONObject server)
{
    int teamSize = ReadInt(server, "teamSize");

    return teamSize > 0 ? teamSize : DEFAULT_TEAM_SIZE;
}

bool ReadString(JSONObject data, const char[] key, char[] buffer, int maxlength)
{
    buffer[0] = '\0';

    if (!data.HasKey(key) || data.IsNull(key))
        return false;

    return data.GetString(key, buffer, maxlength) && buffer[0] != '\0';
}

int ReadInt(JSONObject data, const char[] key)
{
    if (!data.HasKey(key) || data.IsNull(key))
        return 0;

    return data.GetInt(key);
}
