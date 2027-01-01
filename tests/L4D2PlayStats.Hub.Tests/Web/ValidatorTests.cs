using System.Text.Json;
using FluentValidation;
using L4D2PlayStats.Hub.Core.Modules.GameModes;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Skins.Settings;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Admin;
using L4D2PlayStats.Hub.Web.Models.AntiCheat;
using L4D2PlayStats.Hub.Web.Models.Community;
using L4D2PlayStats.Hub.Web.Models.Live;
using L4D2PlayStats.Hub.Web.Models.Players;
using L4D2PlayStats.Hub.Web.Models.Punishments;
using L4D2PlayStats.Hub.Web.Models.Skins;
using L4D2PlayStats.Hub.Web.Validators.Admin;
using L4D2PlayStats.Hub.Web.Validators.AntiCheat;
using L4D2PlayStats.Hub.Web.Validators.Community;
using L4D2PlayStats.Hub.Web.Validators.Live;
using L4D2PlayStats.Hub.Web.Validators.Players;
using L4D2PlayStats.Hub.Web.Validators.Punishments;
using L4D2PlayStats.Hub.Web.Validators.Skins;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class ValidatorTests
{
    private const string WebProject = "src/L4D2PlayStats.Hub.Web";

    [TestMethod]
    [DataRow("76561197960287930")]
    [DataRow("STEAM_0:0:11101")]
    [DataRow("STEAM_1:0:11101")]
    [DataRow("[U:1:22202]")]
    [DataRow("https://steamcommunity.com/profiles/76561197960287930")]
    public void EverySteamIdFormatIsAccepted(string communityId)
    {
        Assert.IsNull(Error(new ChatBanCommandValidator(), new ChatBanCommand { CommunityId = communityId }));
        Assert.IsNull(Error(new AdministratorFormValidator(), new AdministratorForm { CommunityId = communityId, SiteAccess = true }));
        Assert.IsNull(Error(new PlayerFormValidator(), new PlayerForm { CommunityId = communityId }));
        Assert.IsNull(Error(new AntiCheatAccessPlayerCommandValidator(), new AntiCheatAccessPlayerCommand { Player = communityId }));
    }

    [TestMethod]
    [DataRow(null, WebConsts.SteamIdRequiredMessage)]
    [DataRow("   ", WebConsts.SteamIdRequiredMessage)]
    [DataRow("123", WebConsts.SteamIdInvalidMessage)]
    [DataRow("STEAM_X", WebConsts.SteamIdInvalidMessage)]
    public void TheApiCommandsTellAMissingSteamIdFromAnInvalidOne(string? communityId, string expected)
    {
        Assert.AreEqual(expected, Error(new ChatBanCommandValidator(), new ChatBanCommand { CommunityId = communityId }));
        Assert.AreEqual(expected, Error(new AntiCheatAccessPlayerCommandValidator(), new AntiCheatAccessPlayerCommand { Player = communityId }));
        Assert.AreEqual(expected, Error(new SkinOwnershipCommandValidator(), new SkinOwnershipCommand { CommunityId = communityId, SkinId = "skin" }));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("not an id")]
    public void TheAdministrationFormsKeepTheirSteamIdMessage(string? communityId)
    {
        Assert.AreEqual(WebConsts.InvalidSteamIdMessage, Error(new AdministratorFormValidator(), new AdministratorForm { CommunityId = communityId, SiteAccess = true }));
        Assert.AreEqual(WebConsts.InvalidSteamIdMessage, Error(new PlayerFormValidator(), new PlayerForm { CommunityId = communityId }));
        Assert.AreEqual(WebConsts.InvalidSteamIdMessage, Error(new BlockVoterFormValidator(), new BlockVoterForm { CommunityId = communityId }));
        Assert.AreEqual(WebConsts.InvalidSteamIdMessage, Error(new ForcedNameFormValidator(), new ForcedNameForm { CommunityId = communityId, Name = "Ellis" }));
        Assert.AreEqual(WebConsts.InvalidSteamIdMessage, Error(new PunishmentFormValidator(), new PunishmentForm { CommunityId = communityId, Points = 150, Reason = "Left", AppliesAt = "2026-12-04T10:00" }));
    }

    [TestMethod]
    public void AForcedNameNeedsAName()
    {
        Assert.AreEqual(WebConsts.ForcedNameInvalidNameMessage, Error(new ForcedNameFormValidator(), new ForcedNameForm { CommunityId = "76561197960287930", Name = "  " }));
        Assert.IsNull(Error(new ForcedNameFormValidator(), new ForcedNameForm { CommunityId = "76561197960287930", Name = "Ellis" }));
    }

    [TestMethod]
    public void TheFormsWithANameNeedIt()
    {
        Assert.AreEqual(WebConsts.NameRequiredMessage, Error(new ServerFormValidator(), new ServerForm { Name = " " }));
        Assert.IsNull(Error(new ServerFormValidator(), new ServerForm { Name = "Server" }));
        Assert.AreEqual(WebConsts.NameRequiredMessage, Error(new GameModeRuleValidator(), new GameModeRule { Name = "" }));
        Assert.IsNull(Error(new GameModeRuleValidator(), new GameModeRule { Name = "ZoneMod" }));
    }

    [TestMethod]
    [DataRow(null, true)]
    [DataRow("  ", true)]
    [DataRow("play.example.com:27015", true)]
    [DataRow("server.example.com", true)]
    [DataRow(" 200.100.50.1:27015 ", true)]
    [DataRow("203.0.113.10", true)]
    [DataRow("play.example.com:0", false)]
    [DataRow("play.example.com:65536", false)]
    [DataRow("play.example.com:27015:1", false)]
    [DataRow(":27015", false)]
    [DataRow("play.example.com/connect", false)]
    [DataRow("javascript:alert(1)", false)]
    [DataRow("play example com", false)]
    [DataRow("\"><script>", false)]
    public void TheAddressesOfAServerAreADnsNameOrAnIpWithOrWithoutAPort(string? address, bool valid)
    {
        var expected = valid ? null : WebConsts.ServerAddressInvalidMessage;

        Assert.AreEqual(expected, Error(new ServerFormValidator(), new ServerForm { Name = "Server", Address = address }));
        Assert.AreEqual(expected, Error(new ServerFormValidator(), new ServerForm { Name = "Server", AlternativeAddress = address }));
    }

    [TestMethod]
    public void AnAddressOfAServerFitsItsColumn()
    {
        var label = new string('a', 60);
        var fits = $"{label}.{label}.{label}.com";
        var tooLong = $"{label}.{label}.{label}.{label}.com";

        Assert.IsNull(Error(new ServerFormValidator(), new ServerForm { Name = "Server", Address = fits }));
        Assert.AreEqual(WebConsts.ServerAddressInvalidMessage, Error(new ServerFormValidator(), new ServerForm { Name = "Server", Address = tooLong }));
    }

    [TestMethod]
    [DataRow(null, null, null)]
    [DataRow(" ", 60, null)]
    [DataRow("76561197960287930", 900, null)]
    [DataRow("not an id", 120, WebConsts.InvalidSteamIdMessage)]
    [DataRow(null, 59, WebConsts.ServerBroadcastDelayInvalidMessage)]
    [DataRow(null, 901, WebConsts.ServerBroadcastDelayInvalidMessage)]
    public void TheBroadcastOfAServerTakesASteamAccountAndADelayWithinItsLimits(string? account, int? delayInSeconds, string? expected)
    {
        Assert.AreEqual(expected, Error(new ServerBroadcastFormValidator(), new ServerBroadcastForm { Account = account, DelayInSeconds = delayInSeconds }));
    }

    [TestMethod]
    [DataRow(null, null, null, null, null)]
    [DataRow("{campaign} {score} | {server}", 1, 0, 30, null)]
    [DataRow("{campaign}", 30, 600, 3600, null)]
    [DataRow(null, 0, null, null, WebConsts.ServerBroadcastPlayersInvalidMessage)]
    [DataRow(null, 31, null, null, WebConsts.ServerBroadcastPlayersInvalidMessage)]
    [DataRow(null, null, -1, null, WebConsts.ServerBroadcastStartAfterInvalidMessage)]
    [DataRow(null, null, 601, null, WebConsts.ServerBroadcastStartAfterInvalidMessage)]
    [DataRow(null, null, null, 29, WebConsts.ServerBroadcastStopAfterInvalidMessage)]
    [DataRow(null, null, null, 3601, WebConsts.ServerBroadcastStopAfterInvalidMessage)]
    public void TheBroadcastOfAServerTakesATitleAndNumbersWithinTheirLimits(string? title, int? minimumPlayers, int? startAfterSeconds, int? stopAfterSeconds, string? expected)
    {
        var form = new ServerBroadcastForm
        {
            Title = title,
            MinimumPlayers = minimumPlayers,
            StartAfterSeconds = startAfterSeconds,
            StopAfterSeconds = stopAfterSeconds
        };

        Assert.AreEqual(expected, Error(new ServerBroadcastFormValidator(), form));
    }

    [TestMethod]
    [DataRow(null, null)]
    [DataRow(1, null)]
    [DataRow(10, null)]
    [DataRow(0, WebConsts.ServerBroadcastMaximumPerMatchInvalidMessage)]
    [DataRow(11, WebConsts.ServerBroadcastMaximumPerMatchInvalidMessage)]
    public void TheBroadcastOfAServerTakesItsBroadcastsPerMatchWithinTheirLimits(int? maximumPerMatch, string? expected)
    {
        Assert.AreEqual(expected, Error(new ServerBroadcastFormValidator(), new ServerBroadcastForm { MaximumPerMatch = maximumPerMatch }));
    }

    [TestMethod]
    [DataRow(null, null, null, null)]
    [DataRow(BroadcastVideoQuality.Hd720, BroadcastFramesPerSecond.Fps30, 2000, null)]
    [DataRow(BroadcastVideoQuality.FullHd1080, BroadcastFramesPerSecond.Fps60, 20000, null)]
    [DataRow((BroadcastVideoQuality)2, null, null, WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow(null, (BroadcastFramesPerSecond)2, null, WebConsts.ServerBroadcastValueInvalidMessage)]
    [DataRow(null, null, 1999, WebConsts.ServerBroadcastVideoBitrateInvalidMessage)]
    [DataRow(null, null, 20001, WebConsts.ServerBroadcastVideoBitrateInvalidMessage)]
    public void TheBroadcastOfAServerTakesAVideoQualityAFrameRateAndABitrateWithinItsLimits(BroadcastVideoQuality? videoQuality, BroadcastFramesPerSecond? framesPerSecond, int? videoBitrateInKbps, string? expected)
    {
        var form = new ServerBroadcastForm
        {
            VideoQuality = videoQuality,
            FramesPerSecond = framesPerSecond,
            VideoBitrateInKbps = videoBitrateInKbps
        };

        Assert.AreEqual(expected, Error(new ServerBroadcastFormValidator(), form));
    }

    [TestMethod]
    public void TheMessagesOfTheBroadcastSayTheLimitsTheValidatorUses()
    {
        Assert.Contains($"up to {CoreConsts.GameServerBroadcastTitleMaxLength} characters", WebConsts.ServerBroadcastTitleTooLongMessage);
        Assert.Contains($"from {CoreConsts.GameServerBroadcastMinPlayers} to {CoreConsts.GameServerBroadcastMaxPlayers},", WebConsts.ServerBroadcastPlayersInvalidMessage);
        Assert.Contains($"from {CoreConsts.GameServerBroadcastMinStartAfterInSeconds} to {CoreConsts.GameServerBroadcastMaxStartAfterInSeconds},", WebConsts.ServerBroadcastStartAfterInvalidMessage);
        Assert.Contains($"from {CoreConsts.GameServerBroadcastMinStopAfterInSeconds} to {CoreConsts.GameServerBroadcastMaxStopAfterInSeconds},", WebConsts.ServerBroadcastStopAfterInvalidMessage);
        Assert.Contains($"from {CoreConsts.GameServerBroadcastMinPerMatch} to {CoreConsts.GameServerBroadcastMaxPerMatch},", WebConsts.ServerBroadcastMaximumPerMatchInvalidMessage);
        Assert.Contains($"from {CoreConsts.GameServerBroadcastMinDelayInSeconds} to {CoreConsts.GameServerBroadcastMaxDelayInSeconds} seconds", WebConsts.ServerBroadcastDelayInvalidMessage);
        Assert.Contains($"from {CoreConsts.GameServerBroadcastMinVideoBitrateInKbps} to {CoreConsts.GameServerBroadcastMaxVideoBitrateInKbps} kbps", WebConsts.ServerBroadcastVideoBitrateInvalidMessage);
    }

    [TestMethod]
    [DataRow("pt-BR")]
    [DataRow("es-ES")]
    public void TheTranslatedMessagesOfTheBroadcastSayTheSameLimits(string culture)
    {
        var translations = Translations(culture);

        Assert.Contains($" {CoreConsts.GameServerBroadcastTitleMaxLength} ", translations[WebConsts.ServerBroadcastTitleTooLongMessage]);
        Assert.Contains($" {CoreConsts.GameServerBroadcastMinPlayers} a {CoreConsts.GameServerBroadcastMaxPlayers},", translations[WebConsts.ServerBroadcastPlayersInvalidMessage]);
        Assert.Contains($" {CoreConsts.GameServerBroadcastMinStartAfterInSeconds} a {CoreConsts.GameServerBroadcastMaxStartAfterInSeconds},", translations[WebConsts.ServerBroadcastStartAfterInvalidMessage]);
        Assert.Contains($" {CoreConsts.GameServerBroadcastMinStopAfterInSeconds} a {CoreConsts.GameServerBroadcastMaxStopAfterInSeconds},", translations[WebConsts.ServerBroadcastStopAfterInvalidMessage]);
        Assert.Contains($" {CoreConsts.GameServerBroadcastMinPerMatch} a {CoreConsts.GameServerBroadcastMaxPerMatch},", translations[WebConsts.ServerBroadcastMaximumPerMatchInvalidMessage]);
        Assert.Contains($" {CoreConsts.GameServerBroadcastMinDelayInSeconds} a {CoreConsts.GameServerBroadcastMaxDelayInSeconds} ", translations[WebConsts.ServerBroadcastDelayInvalidMessage]);
        Assert.Contains($" {CoreConsts.GameServerBroadcastMinVideoBitrateInKbps} a {CoreConsts.GameServerBroadcastMaxVideoBitrateInKbps} kbps", translations[WebConsts.ServerBroadcastVideoBitrateInvalidMessage]);
    }

    [TestMethod]
    public void TheTitleOfTheBroadcastOfAServerHasAtMostAHundredCharacters()
    {
        var validator = new ServerBroadcastFormValidator();

        Assert.IsNull(Error(validator, new ServerBroadcastForm { Title = new string('a', 100) }));
        Assert.AreEqual(WebConsts.ServerBroadcastTitleTooLongMessage, Error(validator, new ServerBroadcastForm { Title = new string('a', 101) }));
    }

    [TestMethod]
    [DataRow(null, "c1m1_hotel", false)]
    [DataRow("Dead Center", null, false)]
    [DataRow("Dead Center", " , ;\n", false)]
    [DataRow("Dead Center", "c1m1_hotel, c1m2_streets", true)]
    public void ACampaignNeedsANameAndAMap(string? name, string? maps, bool valid)
    {
        var error = Error(new CampaignFormValidator(), new CampaignForm { Name = name, Maps = maps });

        Assert.AreEqual(valid ? null : WebConsts.CampaignRequiredMessage, error);
    }

    [TestMethod]
    public void ARemoteCommandIsRequired()
    {
        Assert.AreEqual(WebConsts.InvalidRemoteCommandMessage, Error(new RemoteCommandFormValidator(), new RemoteCommandForm { ServerId = 1, Command = "" }));
        Assert.IsNull(Error(new RemoteCommandFormValidator(), new RemoteCommandForm { ServerId = 1, Command = "sm_forcestart" }));
    }

    [TestMethod]
    [DataRow("everyone", null)]
    [DataRow("listed", null)]
    [DataRow("nobody", WebConsts.AntiCheatModeInvalidMessage)]
    [DataRow(null, WebConsts.AntiCheatModeInvalidMessage)]
    public void TheAntiCheatModeMustBeKnown(string? mode, string? expected)
    {
        Assert.AreEqual(expected, Error(new AntiCheatAccessModeCommandValidator(), new AntiCheatAccessModeCommand { Mode = mode }));
    }

    [TestMethod]
    [DataRow(null, "Left", "2026-12-04T10:00", null, WebConsts.PunishmentPointsInvalidMessage)]
    [DataRow(0, "Left", "2026-12-04T10:00", null, WebConsts.PunishmentPointsInvalidMessage)]
    [DataRow(10001, "Left", "2026-12-04T10:00", null, WebConsts.PunishmentPointsInvalidMessage)]
    [DataRow(150, "  ", "2026-12-04T10:00", null, WebConsts.PunishmentReasonRequiredMessage)]
    [DataRow(150, "Left", "yesterday", null, WebConsts.PunishmentDateInvalidMessage)]
    [DataRow(150, "Left", null, null, WebConsts.PunishmentDateInvalidMessage)]
    [DataRow(150, "Left", "2026-12-04T10:00", 0, WebConsts.PunishmentMatchInvalidMessage)]
    public void APunishmentNeedsPointsAReasonAndADate(int? points, string? reason, string? appliesAt, int? matchId, string expected)
    {
        Assert.AreEqual(expected, Error(new PunishmentFormValidator(), new PunishmentForm { CommunityId = "76561197960287930", Points = points, Reason = reason, AppliesAt = appliesAt, MatchId = matchId }));
    }

    [TestMethod]
    public void AValidPunishmentPasses()
    {
        Assert.IsNull(Error(new PunishmentFormValidator(), new PunishmentForm { CommunityId = "STEAM_1:0:11101", Points = 150, Reason = "Left the match", AppliesAt = "2026-12-04T10:00", MatchId = 12 }));
        Assert.IsNull(Error(new PunishmentFormValidator(), new PunishmentForm { Id = 3, Points = 1, Reason = "Left the match", AppliesAt = "2026-12-04T10:00:00" }));
    }

    [TestMethod]
    public void APresetReasonNeedsNoTextButOtherDoes()
    {
        Assert.IsNull(Error(new PunishmentFormValidator(), new PunishmentForm { Id = 3, Points = 1, ReasonChoice = WebConsts.PunishmentReasons[0], AppliesAt = "2026-12-04T10:00" }));
        Assert.AreEqual(WebConsts.PunishmentReasonRequiredMessage, Error(new PunishmentFormValidator(), new PunishmentForm { Id = 3, Points = 1, ReasonChoice = WebConsts.PunishmentReasonOther, Reason = " ", AppliesAt = "2026-12-04T10:00" }));
        Assert.AreEqual(WebConsts.PunishmentReasonRequiredMessage, Error(new PunishmentFormValidator(), new PunishmentForm { Id = 3, Points = 1, ReasonChoice = "Unknown", Reason = "Left", AppliesAt = "2026-12-04T10:00" }));
    }

    [TestMethod]
    [DataRow(null, true)]
    [DataRow(-1, false)]
    [DataRow(0, false)]
    [DataRow(1, true)]
    [DataRow(100000, true)]
    [DataRow(1000000, false)]
    public void ASkinPriceStaysWithinItsLimits(int? price, bool valid)
    {
        var error = Error(new SkinPriceCommandValidator(), new SkinPriceCommand { Price = price });

        Assert.AreEqual(valid ? null : WebConsts.SkinPriceInvalidMessage, error);
    }

    [TestMethod]
    public void AGiftNeedsASkin()
    {
        Assert.AreEqual(WebConsts.SkinRequiredMessage, Error(new SkinOwnershipCommandValidator(), new SkinOwnershipCommand { CommunityId = "76561197960287930", SkinId = "" }));
    }

    [TestMethod]
    public void TheSkinShopAddressesMustBeWebAddresses()
    {
        Assert.IsNull(Error(new SkinShopSettingsValidator(), new SkinShopSettings { AssetsUrl = "https://cdn.example.com", CatalogUrl = "http://example.com/skins.json" }));
        Assert.AreEqual(WebConsts.SkinSettingsInvalidUrl, Error(new SkinShopSettingsValidator(), new SkinShopSettings { AuthorContactUrl = "ftp://example.com" }));
    }

    [TestMethod]
    [DataRow("pt-BR")]
    [DataRow("es-ES")]
    public void EveryValidationMessageIsTranslated(string culture)
    {
        var translations = Translations(culture);

        string[] messages =
        [
            WebConsts.InvalidSteamIdMessage, WebConsts.SteamIdRequiredMessage, WebConsts.SteamIdInvalidMessage, WebConsts.NameRequiredMessage,
            WebConsts.CampaignRequiredMessage, WebConsts.ServerInUseMessage, WebConsts.LastAdministratorMessage, WebConsts.InvalidRemoteCommandMessage,
            WebConsts.AntiCheatModeInvalidMessage, WebConsts.SkinPriceInvalidMessage, WebConsts.SkinRequiredMessage, WebConsts.PunishmentPointsInvalidMessage,
            WebConsts.ForcedNameInvalidNameMessage, WebConsts.SkinSettingsInvalidUrl, WebConsts.PunishmentReasonRequiredMessage, WebConsts.PunishmentDateInvalidMessage,
            WebConsts.PunishmentMatchInvalidMessage, WebConsts.PunishmentNotFoundMessage, WebConsts.ServerBroadcastDelayInvalidMessage,
            WebConsts.ServerBroadcastValueInvalidMessage, WebConsts.ServerBroadcastVideoBitrateInvalidMessage, WebConsts.ServerAddressInvalidMessage
        ];

        var missing = messages.Where(message => !translations.ContainsKey(message)).ToList();

        Assert.IsEmpty(missing, string.Join(" | ", missing));
    }

    private static string? Error<T>(IValidator<T> validator, T command)
    {
        var result = validator.Validate(command);

        return result.IsValid ? null : result.Errors[0].ErrorMessage;
    }

    private static Dictionary<string, string> Translations(string culture)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, WebProject)))
            directory = directory.Parent;

        Assert.IsNotNull(directory);

        var folder = Path.Combine(directory.FullName, WebProject, "Resources");
        var texts = new Dictionary<string, string>();

        foreach (var file in Directory.EnumerateFiles(folder, $"{culture}*.json"))
        foreach (var pair in JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? [])
            texts[pair.Key] = pair.Value;

        return texts;
    }
}
