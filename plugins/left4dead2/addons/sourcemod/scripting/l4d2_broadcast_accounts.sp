#pragma semicolon 1
#pragma newdecls required

#include <sourcemod>
#include <l4d2_playstats_hub>

#define ACCOUNTS_PATH "/api/broadcast-accounts"
#define LIBRARY "l4d2_broadcast_accounts"
#define CACHE_FILE "data/l4d2_broadcast_accounts_%d.txt"
#define CACHE_ROOT "BroadcastAccounts"
#define CACHE_VALUE "1"
#define REFRESH_INTERVAL 300.0
#define STEAM_ID_LENGTH 32
#define ADMIN_NAME "Broadcast account"
#define ADMIN_IMMUNITY 101
#define VOTE_COMMAND "callvote"
#define VOTE_KICK "Kick"
#define VOTE_ARGUMENT_LENGTH 16
#define TEAM_EVENT "player_team"
#define TEAM_SPECTATOR 1
#define WATCH_INTERVAL 5.0
#define ALONE_REASON "The server has no players"

public Plugin myinfo =
{
    name        = "L4D2 - Broadcast accounts",
    author      = "Altair Sossai",
    description = "Tells the other plugins which Steam account broadcasts the matches of this server, as chosen on L4D2 PlayStats Hub, protects it from kicks, bans and kick votes, keeps it among the spectators and disconnects it from a server with no players",
    version     = "1.2.0",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

ArrayList g_hAccounts;

ConVar g_cvAloneTimeout;

bool
    g_bPending = false,
    g_bFailing = false;

float g_fAloneSince = 0.0;

public APLRes AskPluginLoad2(Handle myself, bool late, char[] error, int err_max)
{
    CreateNative("L4D2Broadcast_IsBroadcastAccount", Native_IsBroadcastAccount);
    RegPluginLibrary(LIBRARY);

    return APLRes_Success;
}

public void OnPluginStart()
{
    PlayStatsHub_CreateConVars();

    g_cvAloneTimeout = CreateConVar("l4d2_broadcast_alone_timeout", "600", "Seconds the broadcast account stays on the server with no other player before it is disconnected (0 = it is never disconnected)", FCVAR_NOTIFY, true, 0.0);

    g_hAccounts = new ArrayList(ByteCountToCells(STEAM_ID_LENGTH));

    AddCommandListener(Listener_CallVote, VOTE_COMMAND);
    HookEvent(TEAM_EVENT, Event_PlayerTeam);

    CreateTimer(REFRESH_INTERVAL, Timer_Refresh, _, TIMER_REPEAT);
    CreateTimer(WATCH_INTERVAL, Timer_Watch, _, TIMER_REPEAT);

    LoadCache();

    if (g_hAccounts.Length > 0)
        DumpAdminCache(AdminCache_Admins, true);
}

public void OnConfigsExecuted()
{
    Refresh();
}

public void OnServerExitHibernation()
{
    Refresh();
}

public void OnRebuildAdminCache(AdminCachePart part)
{
    if (part != AdminCache_Admins)
        return;

    char steamId[STEAM_ID_LENGTH];

    for (int i = 0; i < g_hAccounts.Length; i++)
    {
        g_hAccounts.GetString(i, steamId, sizeof(steamId));

        Protect(steamId);
    }
}

any Native_IsBroadcastAccount(Handle plugin, int numParams)
{
    return IsBroadcastAccount(GetNativeCell(1));
}

Action Listener_CallVote(int client, const char[] command, int argc)
{
    char issue[VOTE_ARGUMENT_LENGTH];
    GetCmdArg(1, issue, sizeof(issue));

    if (!StrEqual(issue, VOTE_KICK, false))
        return Plugin_Continue;

    char userId[VOTE_ARGUMENT_LENGTH];
    GetCmdArg(2, userId, sizeof(userId));

    int target = GetClientOfUserId(StringToInt(userId));

    return IsBroadcastAccount(target) ? Plugin_Handled : Plugin_Continue;
}

void Event_PlayerTeam(Event event, const char[] name, bool dontBroadcast)
{
    if (event.GetBool("disconnect") || event.GetInt("team") <= TEAM_SPECTATOR)
        return;

    int userId = event.GetInt("userid");
    int client = GetClientOfUserId(userId);

    if (IsBroadcastAccount(client))
        RequestFrame(Frame_Spectate, userId);
}

void Frame_Spectate(int userId)
{
    int client = GetClientOfUserId(userId);

    Spectate(client);
}

void Spectate(int client)
{
    if (IsBroadcastAccount(client) && IsClientInGame(client) && GetClientTeam(client) > TEAM_SPECTATOR)
        ChangeClientTeam(client, TEAM_SPECTATOR);
}

Action Timer_Watch(Handle timer)
{
    int accounts = 0;
    int players = 0;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsClientConnected(client) || IsFakeClient(client))
            continue;

        if (!IsBroadcastAccount(client))
        {
            players++;
            continue;
        }

        accounts++;
        Spectate(client);
    }

    if (accounts == 0 || players > 0)
    {
        g_fAloneSince = 0.0;
        return Plugin_Continue;
    }

    float now = GetEngineTime();

    if (g_fAloneSince == 0.0)
        g_fAloneSince = now;

    int timeout = g_cvAloneTimeout.IntValue;

    if (timeout <= 0 || now - g_fAloneSince < timeout)
        return Plugin_Continue;

    g_fAloneSince = 0.0;

    LogMessage("The broadcast account was disconnected: no other player on the server for %d seconds", timeout);

    for (int client = 1; client <= MaxClients; client++)
    {
        if (IsBroadcastAccount(client))
            KickClient(client, ALONE_REASON);
    }

    return Plugin_Continue;
}

bool IsBroadcastAccount(int client)
{
    if (client < 1 || client > MaxClients || !IsClientConnected(client) || IsFakeClient(client))
        return false;

    char steamId[STEAM_ID_LENGTH];
    if (!GetClientAuthId(client, AuthId_SteamID64, steamId, sizeof(steamId)))
        return false;

    return g_hAccounts.FindString(steamId) != -1;
}

Action Timer_Refresh(Handle timer)
{
    Refresh();

    return Plugin_Continue;
}

void Refresh()
{
    if (g_bPending || !PlayStatsHub_IsConfigured())
        return;

    HTTPRequest request = PlayStatsHub_CreateRequest(ACCOUNTS_PATH);
    if (request == null)
        return;

    g_bPending = true;
    request.Get(Refresh_Response);
}

void Refresh_Response(HTTPResponse response, any value)
{
    g_bPending = false;

    if (response.Status != HTTPStatus_OK || !PlayStatsHub_HasJson(response))
    {
        if (!g_bFailing)
            LogError("The site did not give the broadcast accounts (HTTP %d); the last list read stays in use", response.Status);

        g_bFailing = true;
        return;
    }

    g_bFailing = false;

    JSONObject result = view_as<JSONObject>(response.Data);

    JSONArray accounts = view_as<JSONArray>(result.Get("accounts"));
    if (accounts == null)
        return;

    ArrayList read = new ArrayList(ByteCountToCells(STEAM_ID_LENGTH));
    char steamId[STEAM_ID_LENGTH];

    for (int i = 0; i < accounts.Length; i++)
    {
        if (accounts.GetString(i, steamId, sizeof(steamId)) && steamId[0] != '\0')
            read.PushString(steamId);
    }

    delete accounts;

    if (IsSameList(read))
    {
        delete read;
        return;
    }

    delete g_hAccounts;
    g_hAccounts = read;

    SaveCache();
    DumpAdminCache(AdminCache_Admins, true);

    LogMessage("%d broadcast accounts read from the site", g_hAccounts.Length);
}

void Protect(const char[] steamId)
{
    AdminId admin = FindAdminByIdentity(AUTHMETHOD_STEAM, steamId);

    if (admin == INVALID_ADMIN_ID)
    {
        admin = CreateAdmin(ADMIN_NAME);

        if (!admin.BindIdentity(AUTHMETHOD_STEAM, steamId))
        {
            RemoveAdmin(admin);
            LogError("Could not protect the broadcast account %s from kicks and bans", steamId);
            return;
        }
    }

    if (admin.ImmunityLevel < ADMIN_IMMUNITY)
        admin.ImmunityLevel = ADMIN_IMMUNITY;
}

bool IsSameList(ArrayList accounts)
{
    if (accounts.Length != g_hAccounts.Length)
        return false;

    char steamId[STEAM_ID_LENGTH];

    for (int i = 0; i < accounts.Length; i++)
    {
        accounts.GetString(i, steamId, sizeof(steamId));

        if (g_hAccounts.FindString(steamId) == -1)
            return false;
    }

    return true;
}

void LoadCache()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), CACHE_FILE);

    if (!FileExists(path))
        return;

    KeyValues cache = new KeyValues(CACHE_ROOT);

    if (!cache.ImportFromFile(path))
    {
        delete cache;
        return;
    }

    char steamId[STEAM_ID_LENGTH];

    if (cache.GotoFirstSubKey(false))
    {
        do
        {
            cache.GetSectionName(steamId, sizeof(steamId));

            if (steamId[0] != '\0')
                g_hAccounts.PushString(steamId);
        }
        while (cache.GotoNextKey(false));
    }

    delete cache;
}

void SaveCache()
{
    char path[PLATFORM_MAX_PATH];
    PlayStatsHub_BuildCachePath(path, sizeof(path), CACHE_FILE);

    KeyValues cache = new KeyValues(CACHE_ROOT);

    char steamId[STEAM_ID_LENGTH];

    for (int i = 0; i < g_hAccounts.Length; i++)
    {
        g_hAccounts.GetString(i, steamId, sizeof(steamId));

        cache.SetString(steamId, CACHE_VALUE);
    }

    if (!cache.ExportToFile(path))
        LogError("Could not save the copy of the broadcast accounts in %s", path);

    delete cache;
}
