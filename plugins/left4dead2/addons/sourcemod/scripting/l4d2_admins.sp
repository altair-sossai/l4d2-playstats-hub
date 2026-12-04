#pragma semicolon 1
#pragma newdecls required

#include <sourcemod>
#include <l4d2_playstats_hub>

#define ADMINS_PATH "/api/server-administrators"
#define SYNC_COMMAND "sm_playstats_admins_sync"
#define CACHE_FILE "data/l4d2_admins_%d.txt"
#define CACHE_ROOT "Administrators"
#define HOSTPORT_CVAR "hostport"
#define REFRESH_INTERVAL 300.0
#define STEAM_ID_LENGTH 32
#define NAME_LENGTH 128
#define FLAGS_LENGTH 32
#define VERSION_LENGTH 72
#define KEY_LENGTH 16

enum struct Administrator
{
    char steamId[STEAM_ID_LENGTH];
    char name[NAME_LENGTH];
    char flags[FLAGS_LENGTH];
    int immunity;
}

public Plugin myinfo =
{
    name        = "L4D2 - Administrators",
    author      = "Altair Sossai",
    description = "Gives the game server administrators chosen on L4D2 PlayStats Hub their SourceMod flags and immunity",
    version     = "1.0.1",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

ArrayList g_hAdministrators;

char g_sVersion[VERSION_LENGTH];

bool
    g_bPending = false,
    g_bFailing = false;

public void OnPluginStart()
{
    PlayStatsHub_CreateConVars();

    g_hAdministrators = new ArrayList(sizeof(Administrator));

    RegServerCmd(SYNC_COMMAND, Command_Sync, "Reads the administrators of the game servers from L4D2 PlayStats Hub again");

    CreateTimer(REFRESH_INTERVAL, Timer_Refresh, _, TIMER_REPEAT);

    if (LoadCache())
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

    Administrator administrator;

    for (int i = 0; i < g_hAdministrators.Length; i++)
    {
        g_hAdministrators.GetArray(i, administrator);
        Grant(administrator);
    }
}

Action Command_Sync(int args)
{
    Refresh();

    return Plugin_Handled;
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

    HTTPRequest request = PlayStatsHub_CreateRequest(ADMINS_PATH);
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
            LogError("The site did not give the administrators (HTTP %d); the last list read stays in use", response.Status);

        g_bFailing = true;
        return;
    }

    g_bFailing = false;

    JSONObject result = view_as<JSONObject>(response.Data);

    char version[VERSION_LENGTH];
    result.GetString("version", version, sizeof(version));

    if (StrEqual(version, g_sVersion))
        return;

    JSONArray administrators = view_as<JSONArray>(result.Get("administrators"));
    if (administrators == null)
        return;

    g_hAdministrators.Clear();

    Administrator administrator;

    for (int i = 0; i < administrators.Length; i++)
    {
        JSONObject item = view_as<JSONObject>(administrators.Get(i));

        item.GetString("steamId", administrator.steamId, sizeof(administrator.steamId));
        item.GetString("name", administrator.name, sizeof(administrator.name));
        item.GetString("flags", administrator.flags, sizeof(administrator.flags));
        administrator.immunity = item.GetInt("immunity");

        delete item;

        if (administrator.steamId[0] != '\0' && administrator.flags[0] != '\0')
            g_hAdministrators.PushArray(administrator);
    }

    delete administrators;

    strcopy(g_sVersion, sizeof(g_sVersion), version);

    SaveCache();
    DumpAdminCache(AdminCache_Admins, true);

    LogMessage("%d administrators read from the site", g_hAdministrators.Length);
}

void Grant(Administrator administrator)
{
    AdminId admin = FindAdminByIdentity(AUTHMETHOD_STEAM, administrator.steamId);

    if (admin == INVALID_ADMIN_ID)
    {
        admin = CreateAdmin(administrator.name);

        if (!admin.BindIdentity(AUTHMETHOD_STEAM, administrator.steamId))
        {
            RemoveAdmin(admin);
            LogError("Could not give the administrator %s (%s) the flags of the site", administrator.name, administrator.steamId);
            return;
        }
    }

    AdminFlag flag;

    for (int i = 0; administrator.flags[i] != '\0'; i++)
    {
        if (FindFlagByChar(administrator.flags[i], flag))
            admin.SetFlag(flag, true);
    }

    if (administrator.immunity > admin.ImmunityLevel)
        admin.ImmunityLevel = administrator.immunity;
}

void CachePath(char[] path, int maxlength)
{
    ConVar hostport = FindConVar(HOSTPORT_CVAR);

    BuildPath(Path_SM, path, maxlength, CACHE_FILE, hostport == null ? 0 : hostport.IntValue);
}

bool LoadCache()
{
    char path[PLATFORM_MAX_PATH];
    CachePath(path, sizeof(path));

    if (!FileExists(path))
        return false;

    KeyValues cache = new KeyValues(CACHE_ROOT);
    cache.SetEscapeSequences(true);

    if (!cache.ImportFromFile(path))
    {
        delete cache;
        return false;
    }

    cache.GetString("version", g_sVersion, sizeof(g_sVersion));

    Administrator administrator;

    if (cache.GotoFirstSubKey())
    {
        do
        {
            cache.GetString("steamId", administrator.steamId, sizeof(administrator.steamId));
            cache.GetString("name", administrator.name, sizeof(administrator.name));
            cache.GetString("flags", administrator.flags, sizeof(administrator.flags));
            administrator.immunity = cache.GetNum("immunity");

            if (administrator.steamId[0] != '\0' && administrator.flags[0] != '\0')
                g_hAdministrators.PushArray(administrator);
        }
        while (cache.GotoNextKey());
    }

    delete cache;

    return g_hAdministrators.Length > 0;
}

void SaveCache()
{
    char path[PLATFORM_MAX_PATH];
    CachePath(path, sizeof(path));

    KeyValues cache = new KeyValues(CACHE_ROOT);
    cache.SetEscapeSequences(true);
    cache.SetString("version", g_sVersion);

    Administrator administrator;
    char key[KEY_LENGTH];

    for (int i = 0; i < g_hAdministrators.Length; i++)
    {
        g_hAdministrators.GetArray(i, administrator);
        IntToString(i, key, sizeof(key));

        cache.JumpToKey(key, true);
        cache.SetString("steamId", administrator.steamId);
        cache.SetString("name", administrator.name);
        cache.SetString("flags", administrator.flags);
        cache.SetNum("immunity", administrator.immunity);
        cache.GoBack();
    }

    cache.Rewind();

    if (!cache.ExportToFile(path))
        LogError("Could not save the copy of the administrators in %s", path);

    delete cache;
}
