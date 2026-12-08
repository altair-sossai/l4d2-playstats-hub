using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;
using L4D2PlayStats.Hub.Core.Modules.Queue.Models;
using L4D2PlayStats.Hub.Core.Modules.Queue.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Queue;
using Microsoft.AspNetCore.Mvc;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[ApiController]
[Route(AppConsts.QueueApiRoute)]
[RequireModule(HubModule.Queue)]
[GameServerAuthorize]
public class QueueServerApiController(IQueueService queueService) : ControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        return Result(await queueService.StateAsync(HttpContext.GameServer(), cancellationToken));
    }

    [HttpPost("connections")]
    public async Task<IActionResult> ConnectionAsync([FromBody] QueueCommand? command, CancellationToken cancellationToken)
    {
        var player = SteamIdParser.Parse(command?.Player);

        if (player == null)
            return BadRequest(new { error = AppConsts.QueueBadRequestMessage });

        return Result(await queueService.ConnectAsync(HttpContext.GameServer(), [player.Value], Timeout(command), cancellationToken));
    }

    [HttpPost("disconnections")]
    public async Task<IActionResult> DisconnectionAsync([FromBody] QueueCommand? command, CancellationToken cancellationToken)
    {
        var player = SteamIdParser.Parse(command?.Player);

        if (player == null)
            return BadRequest(new { error = AppConsts.QueueBadRequestMessage });

        return Result(await queueService.DisconnectAsync(HttpContext.GameServer(), player.Value, Timeout(command), cancellationToken));
    }

    [HttpPut("players")]
    public async Task<IActionResult> PlayersAsync([FromBody] QueueCommand? command, CancellationToken cancellationToken)
    {
        var players = Parse(command?.Players);

        if (players == null)
            return BadRequest(new { error = AppConsts.QueueBadRequestMessage });

        return Result(await queueService.ConnectAsync(HttpContext.GameServer(), players, Timeout(command), cancellationToken));
    }

    [HttpPut("teams")]
    public async Task<IActionResult> TeamsAsync([FromBody] QueueCommand? command, CancellationToken cancellationToken)
    {
        var teamA = Parse(command?.TeamA);
        var teamB = Parse(command?.TeamB);

        if (teamA == null || teamB == null)
            return BadRequest(new { error = AppConsts.QueueBadRequestMessage });

        return Result(await queueService.StartGameAsync(HttpContext.GameServer(), teamA, teamB, cancellationToken));
    }

    [HttpPut("winner")]
    public async Task<IActionResult> WinnerAsync([FromBody] QueueCommand? command, CancellationToken cancellationToken)
    {
        return Result(await queueService.WinnerAsync(HttpContext.GameServer(), Team(command?.WinningTeam), cancellationToken));
    }

    [HttpPost("reorganize")]
    public async Task<IActionResult> ReorganizeAsync([FromBody] QueueCommand? command, CancellationToken cancellationToken)
    {
        var winners = Parse(command?.Winners);
        var losers = Parse(command?.Losers);

        if (winners == null || losers == null)
            return BadRequest(new { error = AppConsts.QueueBadRequestMessage });

        return Result(await queueService.ReorganizeAsync(HttpContext.GameServer(), winners, losers, Timeout(command), cancellationToken));
    }

    private OkObjectResult Result(QueueState state)
    {
        return Ok(new QueueServerResult(state));
    }

    private static List<long>? Parse(string[]? players)
    {
        if (players == null)
            return [];

        var parsed = players.Select(SteamIdParser.Parse).ToList();

        return parsed.Any(p => p == null) ? null : parsed.Select(p => p!.Value).ToList();
    }

    private static QueueTeam? Team(int? team)
    {
        return team is { } value && Enum.IsDefined(typeof(QueueTeam), value) ? (QueueTeam)value : null;
    }

    private static int Timeout(QueueCommand? command)
    {
        return command?.Timeout ?? CoreConsts.QueueDefaultTimeoutSeconds;
    }
}
