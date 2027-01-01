#pragma semicolon 1
#pragma newdecls required
#pragma dynamic 16384

#include <sourcemod>
#undef REQUIRE_PLUGIN
#include <l4d2_broadcast_accounts>
#define REQUIRE_PLUGIN
#include <colors>
#include <l4d2_playstats_hub>

#define CLIPS_PATH "/api/clips"
#define CLIP_CAMERA_PATH "/api/clips/%d/camera"
#define CLIP_COMMAND "sm_clip"
#define BROADCAST_ACCOUNTS_LIBRARY "l4d2_broadcast_accounts"
#define OBSERVER_MODE_PROPERTY "m_iObserverMode"
#define OBSERVER_TARGET_PROPERTY "m_hObserverTarget"
#define OBSERVER_MODE_FIRST_PERSON 4
#define OBSERVER_MODE_THIRD_PERSON 5
#define TEAM_SPECTATOR 1
#define STEAM_ID_LENGTH 32
#define NAME_LENGTH 128
#define DESCRIPTION_LENGTH 256
#define STATUS_LENGTH 32
#define ADDRESS_LENGTH 256
#define WATCH_INTERVAL 1.0
#define HISTORY_DURATION 900.0
#define SECONDS_BETWEEN_REQUESTS 3

#define CLIP_TAG "%t %t", "Tag"

public Plugin myinfo =
{
    name        = "L4D2 - Clip",
    author      = "Altair Sossai",
    description = "Keeps a moment of the live broadcast of the match as a clip of the player on L4D2 PlayStats Hub",
    version     = "1.1.0",
    url         = "https://github.com/altair-sossai/l4d2-playstats-hub"
};

// Whom the broadcast was watching, from one moment to another.
enum struct Stretch
{
    char steamId[STEAM_ID_LENGTH];
    float from;
    float to;
}

ArrayList g_hStretches;

bool
    g_bBroadcastAccountsIsAvailable = false,
    g_bFailing = false,
    g_bPending[MAXPLAYERS + 1] = { false, ... };

int g_iNextRequest[MAXPLAYERS + 1];

public APLRes AskPluginLoad2(Handle myself, bool late, char[] error, int err_max)
{
    CreateNative("L4D2Clip_SendCamera", Native_SendCamera);
    RegPluginLibrary("l4d2_clip");

    return APLRes_Success;
}

public void OnPluginStart()
{
    LoadTranslations("l4d2_clip.phrases");

    PlayStatsHub_CreateConVars();

    g_hStretches = new ArrayList(sizeof(Stretch));

    RegConsoleCmd(CLIP_COMMAND, Clip_Command, "Keeps this moment of the live broadcast as a clip on the site. The text after the command describes it");

    CreateTimer(WATCH_INTERVAL, Watch_Timer, _, TIMER_REPEAT);
}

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

public void OnClientPutInServer(int client)
{
    g_bPending[client] = false;
    g_iNextRequest[client] = 0;
}

Action Clip_Command(int client, int args)
{
    if (client == 0 || !IsClientInGame(client) || IsFakeClient(client) || g_bPending[client])
        return Plugin_Handled;

    int wait = g_iNextRequest[client] - GetTime();
    if (wait > 0)
    {
        SayNumber(client, "Cooldown", wait);
        return Plugin_Handled;
    }

    char steamId[STEAM_ID_LENGTH];
    if (!GetClientAuthId(client, AuthId_SteamID64, steamId, sizeof(steamId)))
        return Plugin_Handled;

    HTTPRequest request = PlayStatsHub_CreateShortRequest(CLIPS_PATH);
    if (request == null)
        return Plugin_Handled;

    char name[NAME_LENGTH];
    GetClientName(client, name, sizeof(name));

    char description[DESCRIPTION_LENGTH];
    GetCmdArgString(description, sizeof(description));
    StripQuotes(description);
    TrimString(description);

    int team = GetClientTeam(client);

    JSONObject command = new JSONObject();
    command.SetString("communityId", steamId);
    command.SetString("name", name);
    command.SetInt("team", team < TEAM_SPECTATOR ? TEAM_SPECTATOR : team);
    command.SetString("description", description);

    DataPack pack = new DataPack();
    pack.WriteCell(GetClientUserId(client));
    pack.WriteFloat(GetEngineTime());

    g_bPending[client] = true;
    request.Post(command, Clip_Response, pack);

    delete command;

    return Plugin_Handled;
}

void Clip_Response(HTTPResponse response, DataPack pack)
{
    pack.Reset();

    int client = GetClientOfUserId(pack.ReadCell());
    float moment = pack.ReadFloat();

    delete pack;

    if (client > 0)
    {
        g_bPending[client] = false;
        g_iNextRequest[client] = GetTime() + SECONDS_BETWEEN_REQUESTS;
    }

    if (response.Status == HTTPStatus_NotFound)
    {
        g_bFailing = false;
        Say(client, "Unavailable");
        return;
    }

    char status[STATUS_LENGTH];
    if (response.Status != HTTPStatus_OK || !PlayStatsHub_ReadString(response, "status", status, sizeof(status)))
    {
        if (!g_bFailing)
            LogError("The site did not take a clip (HTTP %d); the next failures are not written until it answers again", response.Status);

        g_bFailing = true;
        Say(client, "Failed");
        return;
    }

    g_bFailing = false;

    JSONObject answer = view_as<JSONObject>(response.Data);

    if (StrEqual(status, "Created"))
    {
        int id = answer.GetInt("id");

        ScheduleCamera(id, moment, answer.GetInt("cameraBefore"), answer.GetInt("cameraAfter"));
        SayCreated(client, id, answer.GetInt("secondsBefore"), answer.GetInt("secondsAfter"));
        return;
    }

    if (StrEqual(status, "Cooldown"))
    {
        int wait = answer.GetInt("waitInSeconds");

        if (client > 0 && wait > SECONDS_BETWEEN_REQUESTS)
            g_iNextRequest[client] = GetTime() + wait;

        SayNumber(client, "Cooldown", wait);
    }
    else if (StrEqual(status, "LimitReached"))
        SayNumber(client, "LimitReached", answer.GetInt("maximum"));
    else if (StrEqual(status, "SpectatorsNotAllowed"))
        Say(client, "SpectatorsNotAllowed");
    else
        Say(client, "NoBroadcast");
}

void Say(int client, const char[] phrase)
{
    if (client > 0 && IsClientInGame(client))
        CPrintToChat(client, CLIP_TAG, phrase);
}

void SayNumber(int client, const char[] phrase, int number)
{
    if (client > 0 && IsClientInGame(client))
        CPrintToChat(client, CLIP_TAG, phrase, number);
}

void SayCreated(int client, int id, int secondsBefore, int secondsAfter)
{
    if (client <= 0 || !IsClientInGame(client))
        return;

    CPrintToChat(client, CLIP_TAG, "Created", secondsBefore, secondsAfter);

    char site[PLAYSTATS_HUB_URL_LENGTH];
    if (!PlayStatsHub_GetChatAddress(site, sizeof(site)))
        return;

    char address[ADDRESS_LENGTH];
    FormatEx(address, sizeof(address), "%s/clips/%d", site, id);

    CPrintToChat(client, CLIP_TAG, "Address", address);
}

Action Watch_Timer(Handle timer)
{
    float now = GetEngineTime();

    char steamId[STEAM_ID_LENGTH];
    if (GetWatchedPlayer(steamId, sizeof(steamId)))
        Watch(steamId, now);

    while (g_hStretches.Length > 0 && g_hStretches.Get(0, Stretch::to) < now - HISTORY_DURATION)
        g_hStretches.Erase(0);

    return Plugin_Continue;
}

void Watch(const char[] steamId, float now)
{
    int last = g_hStretches.Length - 1;

    Stretch stretch;

    if (last >= 0)
    {
        g_hStretches.GetArray(last, stretch);

        // A few images are missed while the map changes: a stretch goes on only when it was seen just now.
        if (StrEqual(stretch.steamId, steamId) && now - stretch.to <= WATCH_INTERVAL * 2.0)
        {
            g_hStretches.Set(last, now, Stretch::to);
            return;
        }
    }

    strcopy(stretch.steamId, sizeof(stretch.steamId), steamId);
    stretch.from = now - WATCH_INTERVAL;
    stretch.to = now;

    g_hStretches.PushArray(stretch);
}

bool GetWatchedPlayer(char[] steamId, int maxlength)
{
    if (!g_bBroadcastAccountsIsAvailable)
        return false;

    for (int client = 1; client <= MaxClients; client++)
    {
        if (!IsClientInGame(client) || !L4D2Broadcast_IsBroadcastAccount(client))
            continue;

        int mode = GetEntProp(client, Prop_Send, OBSERVER_MODE_PROPERTY);

        if (mode != OBSERVER_MODE_FIRST_PERSON && mode != OBSERVER_MODE_THIRD_PERSON)
            return false;

        int target = GetEntPropEnt(client, Prop_Send, OBSERVER_TARGET_PROPERTY);

        if (target < 1 || target > MaxClients || !IsClientInGame(target) || IsFakeClient(target))
            return false;

        return GetClientAuthId(target, AuthId_SteamID64, steamId, maxlength);
    }

    return false;
}

any Native_SendCamera(Handle plugin, int numParams)
{
    ScheduleCamera(GetNativeCell(1), GetNativeCell(2), GetNativeCell(3), GetNativeCell(4));

    return 0;
}

void ScheduleCamera(int id, float moment, int before, int after)
{
    if (!g_bBroadcastAccountsIsAvailable)
        return;

    // A clip that is not asked with !clip may come well after its moment
    float wait = moment + float(after) + WATCH_INTERVAL - GetEngineTime();

    if (wait < WATCH_INTERVAL)
        wait = WATCH_INTERVAL;

    DataPack pack;
    CreateDataTimer(wait, Camera_Timer, pack);

    pack.WriteCell(id);
    pack.WriteFloat(moment);
    pack.WriteFloat(moment - float(before));
    pack.WriteFloat(moment + float(after));
}

Action Camera_Timer(Handle timer, DataPack pack)
{
    pack.Reset();

    int id = pack.ReadCell();
    float moment = pack.ReadFloat();
    float from = pack.ReadFloat();
    float to = pack.ReadFloat();

    SendCamera(id, moment, from, to);

    return Plugin_Stop;
}

void SendCamera(int id, float moment, float from, float to)
{
    JSONArray stretches = new JSONArray();
    Stretch stretch;

    for (int i = 0; i < g_hStretches.Length; i++)
    {
        g_hStretches.GetArray(i, stretch);

        if (stretch.to <= from || stretch.from >= to)
            continue;

        JSONObject item = new JSONObject();
        item.SetString("communityId", stretch.steamId);
        item.SetFloat("from", (stretch.from < from ? from : stretch.from) - moment);
        item.SetFloat("to", (stretch.to > to ? to : stretch.to) - moment);

        stretches.Push(item);

        delete item;
    }

    if (stretches.Length == 0)
    {
        delete stretches;
        return;
    }

    char path[PLATFORM_MAX_PATH];
    FormatEx(path, sizeof(path), CLIP_CAMERA_PATH, id);

    HTTPRequest request = PlayStatsHub_CreateShortRequest(path);

    if (request == null)
    {
        delete stretches;
        return;
    }

    JSONObject camera = new JSONObject();
    camera.Set("stretches", stretches);

    request.Put(camera, Camera_Response, id);

    delete stretches;
    delete camera;
}

void Camera_Response(HTTPResponse response, int id)
{
    // A clip the player deleted in the meantime is not found, and that is no failure.
    if (response.Status != HTTPStatus_NoContent && response.Status != HTTPStatus_NotFound)
        LogError("The site did not take whom the broadcast was watching in the clip %d (HTTP %d)", id, response.Status);
}
