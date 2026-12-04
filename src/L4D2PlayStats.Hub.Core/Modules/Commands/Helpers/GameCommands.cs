using L4D2PlayStats.Hub.Core.Modules.Commands.Enums;
using L4D2PlayStats.Hub.Core.Modules.Commands.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Commands.Helpers;

public static class GameCommands
{
    public static readonly IReadOnlyList<ServerFlag> Flags =
    [
        new('a', "Reserved slot", "Joins through a reserved slot when the server is full."),
        new('b', "Generic admin", "Basic admin access: the admin menu, sm_who and the commands that plugins give to any admin."),
        new('c', "Kick", "Kicks players."),
        new('d', "Ban", "Bans players. The live page of the site shows these players as admins."),
        new('e', "Unban", "Lifts bans."),
        new('f', "Slay", "Kills or slaps players."),
        new('g', "Change map", "Changes the map."),
        new('h', "Server variables", "Changes the variables of the server (sm_cvar)."),
        new('i', "Configs", "Runs config files."),
        new('j', "Chat", "Admin messages in the chat, mutes and gags."),
        new('k', "Votes", "Starts votes."),
        new('l', "Password", "Sets the password of the server."),
        new('m', "RCON", "Runs server commands through sm_rcon."),
        new('n', "Cheats", "Changes cheat variables and runs cheat commands."),
        new('o', AppConsts.AdministratorCustomFlag, AppConsts.AdministratorCustomFlagDescription, 1),
        new('p', AppConsts.AdministratorCustomFlag, AppConsts.AdministratorCustomFlagDescription, 2),
        new('q', AppConsts.AdministratorCustomFlag, AppConsts.AdministratorCustomFlagDescription, 3),
        new('r', AppConsts.AdministratorCustomFlag, AppConsts.AdministratorCustomFlagDescription, 4),
        new('s', AppConsts.AdministratorCustomFlag, AppConsts.AdministratorCustomFlagDescription, 5),
        new('t', AppConsts.AdministratorCustomFlag, AppConsts.AdministratorCustomFlagDescription, 6),
        new(AppConsts.AdministratorRootFlag, "Root", "Every permission, including the flags that plugins ask for.")
    ];

    public static readonly IReadOnlyList<GameCommand> All =
    [
        new("!forcematch", "i", "Forces the selection of a match mode", true, [GameCommandArgument.MatchMode], ["!fm"]),
        new("!resetmatch", "i", "Unloads the current match mode", true),
        new("!aac", "z", "Turns anti-cheat on or off", true, [GameCommandArgument.AntiCheatState]),
        new("!forcestart", "d", "Forces the round to start without waiting for everyone to ready up", true, Aliases: ["!fs"]),
        new("!forcepause", "d", "Pauses the match", true),
        new("!forceunpause", "d", "Unpauses the match", true),
        new("!map", "g", "Changes the current campaign", true, [GameCommandArgument.Campaign]),
        new("!swapto", "c", "Swaps players between teams", true, [GameCommandArgument.Team, GameCommandArgument.Players]),
        new("!swapteams", "c", "Swaps both teams to the opposite side", true),
        new("!swap", "c", "Moves players to the other team"),
        new("!givetank", "f", "Sets which player will be the tank", true, [GameCommandArgument.Infected]),
        new("!tankshuffle", "f", "Re-picks who will be the tank", true),
        new("!kick", "c", "Kicks a player from the server", true, [GameCommandArgument.Players, GameCommandArgument.Reason]),
        new("!votekick", "ck", "Initiates a vote to kick a player", true, [GameCommandArgument.Players, GameCommandArgument.Reason]),
        new("!ban", "d", "Bans players for a specified amount of time", true, [GameCommandArgument.Players, GameCommandArgument.Minutes, GameCommandArgument.Reason]),
        new("!voteban", "dk", "Initiates a vote to ban a player", true, [GameCommandArgument.Players, GameCommandArgument.Reason]),
        new("!silence", "j", "Silences a player", true, [GameCommandArgument.Players]),
        new("!unsilence", "j", "Removes silence from a player", true, [GameCommandArgument.Players]),
        new("!gag", "j", "Gags a player", true, [GameCommandArgument.Players]),
        new("!ungag", "j", "Removes gag from a player", true, [GameCommandArgument.Players]),
        new("!mute", "j", "Mutes a player", true, [GameCommandArgument.Players]),
        new("!unmute", "j", "Unmutes a player", true, [GameCommandArgument.Players]),
        new("!slay", "f", "Slays a player", true, [GameCommandArgument.Players]),
        new("!crash", "z", "Causes the server to crash and restart to its initial state", true),
        new("!stopmix", "g", "Stops the mix in progress"),
        new("!mix", "g", "Starts a mix at once, without a vote"),
        new("!rmix", "g", "Starts a balanced mix at once, without a vote"),
        new("!setnextcampaign", "g", "Chooses the next campaigns"),
        new("!listcampaigns", "b", "Lists the installed campaigns"),
        new("!refreshcampaigns", "b", "Reads the installed campaigns again"),
        new("!broadcast", "j", "Lets everyone hear your voice"),
        new("!skin", "z", "Turns the weapon skins on or off"),
        new("!fix", "c", "Applies a fix at once, without a vote"),
        new("!slots", "c", "Changes the number of player slots"),
        new("!ftank", "d", "Sets where the Tank spawns"),
        new("!fwitch", "d", "Sets where the Witch spawns"),
        new("!caster", "d", "Registers a player as a caster"),
        new("!resetcasters", "d", "Clears every caster"),
        new("!cchelp", "e", "Lists the fun admin commands")
    ];

    public static IEnumerable<GameCommand> Remote => All.Where(command => command.Remote);

    public static GameCommand? Find(string? name)
    {
        var command = name?.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

        return command == null ? null : All.FirstOrDefault(item => item.AnswersTo(command));
    }

    public static IEnumerable<GameCommand> Allowed(string? flags)
    {
        return All.Where(command => command.AllowedFor(flags));
    }

    public static IEnumerable<GameCommand> NeedingFlag(char letter)
    {
        return All.Where(command => command.Flags.Contains(letter));
    }

    public static IEnumerable<ServerFlag> FlagsIn(string letters)
    {
        return Flags.Where(flag => letters.Contains(flag.Letter));
    }
}
