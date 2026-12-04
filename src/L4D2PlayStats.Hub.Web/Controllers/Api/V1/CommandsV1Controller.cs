using L4D2PlayStats.Hub.Core.Modules.Commands.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Commands.Contracts;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using L4D2PlayStats.Hub.Web.Models.Api.V1.Commands;
using L4D2PlayStats.Hub.Web.Models.Commands;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

/// <summary>
/// The chat commands of the game servers of the site: what each one does, who can use it and when.
/// </summary>
[Tags(AppConsts.PublicApiCommandsTag)]
public class CommandsV1Controller(ISettingsService settingsService, ICommandCatalog commandCatalog) : V1ControllerBase
{
    /// <summary>
    /// Lists the chat commands.
    /// </summary>
    /// <remarks>
    /// The same catalog as the commands page of the site, in sections, with the commands of the features turned off on this site left out. The sections and commands with <c>admin</c> are only for the administrators of the game servers.
    /// </remarks>
    /// <param name="culture">The language of the texts.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <response code="200">The sections of commands.</response>
    /// <response code="400"><c>culture</c> is invalid.</response>
    [HttpGet("commands")]
    [ProducesResponseType<IReadOnlyList<CommandSectionResult>>(StatusCodes.Status200OK, AppConsts.PublicApiJsonContentType)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, AppConsts.PublicApiProblemContentType)]
    public async Task<ActionResult<IReadOnlyList<CommandSectionResult>>> List([FromQuery(Name = AppConsts.PublicApiRootPrefix)] CultureParameters culture, CancellationToken cancellationToken)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        return Ok(commandCatalog.Sections(culture.ToCulture(), modules).Select(Section).ToList());
    }

    private static CommandSectionResult Section(CommandSection section)
    {
        return new CommandSectionResult
        {
            Id = section.Id,
            Title = section.Title,
            Intro = section.Intro,
            Admin = section.Admin,
            Commands = [.. section.Commands.Select(command => Command(command, section.Admin))]
        };
    }

    private static CommandResult Command(CommandEntry command, bool admin)
    {
        return new CommandResult
        {
            Id = command.Id,
            Title = command.Title,
            Names = command.Names,
            Syntax = command.Syntax,
            Who = command.Who,
            When = command.When,
            Admin = command.IsAdmin(admin),
            Flags = command.IsAdmin(admin) ? [.. command.Names.Select(name => (Name: name, Command: GameCommands.Find(name))).Where(item => item.Command != null).Select(item => new CommandFlagsResult { Name = item.Name, Flags = item.Command!.Flags })] : [],
            Description = command.Description,
            Examples = [.. command.Examples.Select(example => new CommandExampleResult { Code = example.Code, Text = example.Text })],
            Notes = command.Notes
        };
    }
}
