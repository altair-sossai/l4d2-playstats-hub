var commandBuilderConfig = JSON.parse(document.getElementById("command-builder-config").textContent);

function livePlayerNames(selector) {
    var source = $(selector);

    if (!source.length)
        return [];

    return $.map(JSON.parse(source.text()), function (player) {
        return player.name;
    });
}

function livePlayersMissing() {
    return !$('#survivors').length;
}

function typedPlayerName() {
    return livePlayersMissing() ? commandBuilderConfig.texts["Type the player name"] : null;
}

function builderCommands() {
    var commands = {};

    $.each(commandBuilderConfig.commands, function (index, command) {
        commands[command.name] = { description: command.description, args: command.args };
    });

    return commands;
}

var terminal = new CommandBuilder({
    modal: '#terminal',
    list: '#commands',
    preview: '#command-preview',
    previewContainer: '#command-container',
    texts: {
        selectCommand: commandBuilderConfig.texts["Select a command"],
        back: commandBuilderConfig.texts["Back"],
        next: commandBuilderConfig.texts["Next"]
    },
    commands: builderCommands(),
    dataSources: {
        wildcards: {
            title: commandBuilderConfig.texts["Select a wildcard"],
            items: function () {
                return ['@all', '@survivors', '@infected'];
            }
        },
        survivors: {
            title: commandBuilderConfig.texts["Select a survivor"],
            input: typedPlayerName,
            items: function () {
                return livePlayerNames('#survivors');
            }
        },
        infected: {
            title: commandBuilderConfig.texts["Select an infected"],
            input: typedPlayerName,
            items: function () {
                return livePlayerNames('#infecteds');
            }
        },
        spectators: {
            title: commandBuilderConfig.texts["Select a spectator"],
            input: typedPlayerName,
            items: function () {
                return livePlayerNames('#spectators');
            }
        },
        players: {
            title: commandBuilderConfig.texts["Select a player"],
            input: typedPlayerName,
            items: function () {
                var sources = terminal.dataSources;

                return []
                    .concat(sources.survivors.items())
                    .concat(sources.infected.items())
                    .concat(sources.spectators.items())
                    .concat(sources.wildcards.items());
            }
        },
        team: {
            title: commandBuilderConfig.texts["Select a team"],
            items: function () {
                return [
                    { displayText: commandBuilderConfig.texts["Spectators"], value: 1 },
                    { displayText: commandBuilderConfig.texts["Survivors"], value: 2 },
                    { displayText: commandBuilderConfig.texts["Infected"], value: 3 }
                ];
            }
        },
        minutes: {
            title: commandBuilderConfig.texts["Select duration in minutes"],
            items: function () {
                return [
                    { displayText: commandBuilderConfig.texts["5 minutes"], value: 5 },
                    { displayText: commandBuilderConfig.texts["10 minutes"], value: 10 },
                    { displayText: commandBuilderConfig.texts["30 minutes"], value: 30 },
                    { displayText: commandBuilderConfig.texts["1 hour"], value: 60 },
                    { displayText: commandBuilderConfig.texts["1 day"], value: 1440 },
                    { displayText: commandBuilderConfig.texts["Permanent"], value: 0 }
                ];
            }
        },
        reason: {
            title: commandBuilderConfig.texts["Select a reason"],
            items: function () {
                return [
                    { displayText: commandBuilderConfig.texts["None"] },
                    commandBuilderConfig.texts["Toxic behavior"],
                    commandBuilderConfig.texts["Griefing"],
                    commandBuilderConfig.texts["Cheating"],
                    commandBuilderConfig.texts["Mic spam"],
                    commandBuilderConfig.texts["AFK"],
                    commandBuilderConfig.texts["Harassment"],
                    commandBuilderConfig.texts["Team kill"],
                    commandBuilderConfig.texts["Rule violation"],
                    commandBuilderConfig.texts["Other"]
                ];
            }
        },
        matchMode: {
            title: commandBuilderConfig.texts["Select the match mode"],
            items: function () {
                return [
                    { displayText: 'ZoneMod', value: 'zonemod' },
                    { displayText: 'ZoneMod Retro', value: 'zoneretro' },
                    { displayText: '3v3 ZoneMod', value: 'zm3v3' },
                    { displayText: '2v2 ZoneMod', value: 'zm2v2' },
                    { displayText: '1v1 ZoneMod', value: 'zm1v1' },

                    { displayText: 'NeoMod Tourney', value: 'neomod' },

                    { displayText: 'NextMod', value: 'nextmod' },
                    { displayText: '3v3 NextMod', value: 'nextmod3v3' },
                    { displayText: '2v2 NextMod', value: 'nextmod2v2' },
                    { displayText: '1v1 NextMod', value: 'nextmod1v1' },

                    { displayText: 'Promod Elite', value: 'pmelite' },
                    { displayText: 'Deadman', value: 'deadman' },

                    { displayText: 'Acemod RV', value: 'acemodrv' },
                    { displayText: '3v3 Acemod RV', value: 'amrv3v3' },
                    { displayText: '2v2 Acemod RV', value: 'amrv2v2' },
                    { displayText: '1v1 Acemod RV', value: 'amrv1v1' },

                    { displayText: 'Equilibrium ', value: 'eq' },
                    { displayText: '3v3 EQ', value: 'eq3v3' },
                    { displayText: '2v2 EQ', value: 'eq2v2' },
                    { displayText: '1v1 EQ', value: 'eq1v1' },

                    { displayText: 'Apex', value: 'apex' },

                    { displayText: 'ZoneHunters', value: 'zonehunters' },
                    { displayText: '3v3 ZoneHunters', value: 'zh3v3' },
                    { displayText: '2v2 ZoneHunters', value: 'zh2v2' },
                    { displayText: '1v1 ZoneHunters', value: 'zh1v1' }
                ];
            }
        },
        antiCheatState: {
            title: commandBuilderConfig.texts["Turn the anti-cheat on or off"],
            items: function () {
                return [
                    { displayText: commandBuilderConfig.texts["Turn on"], value: 'on' },
                    { displayText: commandBuilderConfig.texts["Turn off"], value: 'off' }
                ];
            }
        },
        campaign: {
            title: commandBuilderConfig.texts["Select a campaign"],
            items: function () {
                return [
                    { displayText: 'Dead Center', value: 'c1m1_hotel' },
                    { displayText: 'Dark Carnival', value: 'c2m1_highway' },
                    { displayText: 'Swamp Fever', value: 'c3m1_plankcountry' },
                    { displayText: 'Hard Rain', value: 'c4m1_milltown_a' },
                    { displayText: 'The Parish', value: 'c5m1_waterfront' },
                    { displayText: 'The Passing', value: 'c6m1_riverbank' },
                    { displayText: 'The Sacrifice', value: 'c7m3_port' },
                    { displayText: 'No Mercy', value: 'c8m1_apartment' },
                    { displayText: 'Crash Course', value: 'c9m1_alleys' },
                    { displayText: 'Death Toll', value: 'c10m1_caves' },
                    { displayText: 'Dead Air', value: 'c11m1_greenhouse' },
                    { displayText: 'Blood Harvest', value: 'c12m1_hilltop' },
                    { displayText: 'Cold Stream', value: 'c13m1_alpinecreek' }
                ];
            }
        }
    }
});

$(function () {
    $.ajax({
        url: '/api/campaigns',
        method: 'GET',
        dataType: 'json',
        success: function (campaigns) {
            terminal.dataSources.campaign.items = function () {
                return $.map(campaigns, function (campaign) {
                    return { displayText: campaign.name, value: campaign.maps[0] };
                });
            };
        }
    });
});
