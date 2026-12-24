using L4D2PlayStats.Hub.Core.Modules.AntiCheat.Enums;

namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const string DefaultSiteName = "L4D2 PlayStats";
    public const string DefaultTimeZone = "UTC";
    public const string DefaultCulture = "en-US";

    public const string DatabaseSection = "Database";
    public const string SqliteProvider = "Sqlite";
    public const string SqlServerProvider = "SqlServer";
    public const string PostgreSqlProvider = "PostgreSql";
    public const string MySqlProvider = "MySql";
    public const string DefaultConnectionString = "Data Source=hub.db";

    public const int GameServerKeyBytes = 32;
    public const int GameServerPublicIdMaxLength = 40;
    public const int GameServerPublicIdColumnMaxLength = 60;
    public const int GameServerNameMaxLength = 100;
    public const int GameServerAddressMaxLength = 200;
    public const char GameServerAddressPortSeparator = ':';
    public const int GameServerDescriptionMaxLength = 300;
    public const string GameServerDescriptionLineBreak = "\n";
    public const int GameServerKeyHashMaxLength = 100;
    public const int SettingKeyMaxLength = 100;
    public const int PlayerNameColumnMaxLength = 100;
    public const int ForcedNameMaxLength = 64;
    public const string ForcedNameImportPattern = "^\\s*\"([^\"]+)\"\\s+\"([^\"]*)\"";
    public const int CampaignNameMaxLength = 100;
    public const int MapNameMaxLength = 100;
    public const int GameModeNameMaxLength = 100;
    public const int ConfigurationNameMaxLength = 100;
    public const int StatisticsFileNameMaxLength = 200;
    public const int PunishmentReasonMaxLength = 300;
    public const char GameServerTokenSeparator = ':';
    public const int ServerOnlineWindowInSeconds = 90;
    public const int ServerLastSeenSaveIntervalInSeconds = 60;
    public const int InvalidKeyWindowInMinutes = 10;

    public const int SetupTokenBytes = 16;

    public const int DefaultSeasonLengthInMonths = 2;
    public const int MaxSeasonLengthInMonths = 24;

    public const int UploadRetryWindowInHours = 12;
    public const int MatchClusterGapInHours = 6;
    public const int MatchMinGapInHours = 1;
    public const int MatchMaxGapInHours = 72;
    public const int MatchBackfillBatchSize = 200;
    public const int PlayerDefaultPunishment = 150;
    public const int RankingVisiblePlayers = 50;
    public const int RankingListedPlayers = 100;
    public const int RankingMaxListedPlayers = 500;
    public const int LastMatchesPageSize = 50;
    public const int PlayerRecentMatches = 50;
    public const int MatchListMinSize = 10;
    public const int MatchListMaxSize = 200;
    public const int UnknownCampaignMapGapInHours = 2;
    public const int MaxScore = 10000;

    public const int DefaultWinExperience = 85;
    public const int DefaultLossExperience = -80;
    public const int DefaultRageQuitExperience = -150;
    public const int DefaultMvpExperience = 8;
    public const int DefaultMvpCommonExperience = 6;
    public const int DefaultTankWipeExperience = 50;

    public const int DefaultMinimumMaps = 2;
    public const int DefaultMinimumMapMinutes = 3;
    public const int MaxMinimumMapMinutes = 60;
    public const int DefaultTeamSize = 4;
    public const string AnyConfigurationPattern = "*";

    public const int MixPlayers = 8;
    public const int MostUsedNames = 3;
    public const string UnknownPlayerName = "Unknown";

    public const int PatentMinLevel = 1;
    public const int PatentMaxLevel = 15;
    public const int PatentMinExperience = 0;
    public const int PatentMaxExperience = 2500;
    public const int PatentMaxExperienceMinimum = 100;
    public const int PatentMaxExperienceMaximum = 1000000;
    public const int PatentExperienceRounding = 10;
    public const double PatentCurve = 2;
    public const double PatentCurveMinimum = 1;
    public const double PatentCurveMaximum = 3;
    public const int PatentCurveDecimals = 2;

    public const int SettingsCacheInMinutes = 60;
    public const string SettingsCacheKeyFormat = "settings_{0}";

    public const string SecretPrefix = "enc:v1:";
    public const int SecretKeyBytes = 32;
    public const int SecretNonceBytes = 12;
    public const int SecretTagBytes = 16;
    public const int RankingCacheInMinutes = 60;

    public const long SteamCommunityIdBase = 76561197960265728;
    public const string SteamProfileUrl = "https://steamcommunity.com/profiles/";

    public const int DefaultCommunityMinimumMatchesToVote = 10;
    public const int DefaultCommunityVotesPerDay = 20;
    public const int DefaultCommunityMinimumMatchesToBeCandidate = 1;
    public const int DefaultCommunityCandidatePlayedWithinDays = 0;
    public const int DefaultCommunityMaximumComparisonsPerPlayer = 5;
    public const int DefaultCommunityMinimumComparisonsToBeListed = 5;
    public const int DefaultCommunityMaximumPlayersListed = 100;
    public const int CommunityBallotNames = 4;
    public const int CommunityMaxBallotNames = 10;
    public const int CommunityVotesPageSize = 30;
    public const int DefaultCommunityInitialRating = 1500;
    public const int CommunityMinVotesPerDay = 1;
    public const double CommunityEloScale = 400;
    public const double CommunityEloBase = 10;
    public const double CommunityPointsPerStrength = 173.71779276130073;
    public const double CommunityPriorDeviation = 350;
    public const int CommunityFitIterations = 500;
    public const double CommunityFitTolerance = 0.000001;
    public const double CommunityFitMaxStep = 1;
    public const double CommunityConservativeDeviations = 2;
    public const int CommunityMixMinPlayers = 2;
    public const int CommunityMixMaxPlayers = 16;
    public const double CommunityMixStarWeight = 0.25;
    public const double CommunityMixSpreadWeight = 0.25;
    public const double CommunityMixUncertaintyWeight = 0.1;
    public const double CommunityMixCostTolerance = 15;
    public const double CommunityWinScore = 1;
    public const double CommunityDrawScore = 0.5;
    public const double CommunityLossScore = 0;
    public const int CommunityAnchorPoolSize = 5;
    public const int CommunityOpponentPoolSize = 5;
    public const int CommunityPairSides = 2;

    public const int LiveDelayInSeconds = 15;
    public const int LiveMaxDelayInSeconds = 600;
    public const int LiveRefreshInMilliseconds = 2600;
    public const int LiveMinRefreshInMilliseconds = 1000;
    public const int LiveMaxRefreshInMilliseconds = 60000;
    public const int ServerMinOnlineWindowInSeconds = 30;
    public const int ServerMaxOnlineWindowInSeconds = 3600;
    public const int RemoteCommandMinExpirationInMinutes = 1;
    public const int RemoteCommandMaxExpirationInMinutes = 60;
    public const int LiveConfigurationExpirationInMinutes = 120;
    public const int LiveRoundExpirationInMinutes = 120;
    public const int LiveScoreboardExpirationInMinutes = 10;
    public const int LivePlayersExpirationInMinutes = 120;
    public const int LiveFeedRetentionInMinutes = 60;
    public const int LiveFeedMaxItems = 250;
    public const decimal LiveLatencyLowLimit = 0.1m;
    public const decimal LiveLatencyMediumLimit = 0.2m;
    public const int LiveSurvivorMaxHealth = 100;
    public const int LiveIncapacitatedMaxHealth = 300;
    public const int LiveHealthRedLimit = 25;
    public const int LiveHealthOrangeLimit = 40;
    public const int LivePlayerNameMaxLength = 100;

    public const int SiteChatRetentionInMinutes = 60;
    public const int SiteChatGlobalCooldownInSeconds = 15;
    public const int SiteChatUserCooldownInSeconds = 30;
    public const int SiteChatMaxMessageLength = 200;
    public const int SiteChatMinMessageLength = 10;
    public const int SiteChatMaxCooldownInSeconds = 3600;
    public const int SiteChatRecentSenders = 30;
    public const int ChatBanReasonMaxLength = 300;

    public const string ServerCommandPattern = @"^(!|/|sm_)(\w+)( ([^;\r\n]+))?$";
    public const string ServerCommandPrefix = "sm_";
    public const int ServerCommandMaxLength = 256;
    public const int RemoteCommandExpirationInMinutes = 5;

    public const string AntiCheatModeEveryone = "everyone";
    public const string AntiCheatModeListed = "listed";
    public const string AntiCheatWhitelistName = "whitelist";
    public const string AntiCheatRequiredName = "required";
    public const AntiCheatAccessMode AntiCheatDefaultMode = AntiCheatAccessMode.Listed;
    public const string AntiCheatSyncCommand = "sm_aac sync";
    public const string AntiCheatGameAdminName = "Console";
    public const int AntiCheatAccessNameMaxLength = 64;
    public const int AntiCheatAccessSettingId = 1;
    public const string AntiCheatWhitelistTable = "AntiCheatWhitelist";
    public const string AntiCheatRequiredTable = "AntiCheatRequired";
    public const string AntiCheatAccessSettingsTable = "AntiCheatAccessSettings";

    public const int PlayerConnectionRetentionInMonths = 3;
    public const int PlayerConnectionMinRetentionInMonths = 1;
    public const int PlayerConnectionMaxRetentionInMonths = 60;
    public const int PlayerConnectionCleanupBatchSize = 100;
    public const int IpAddressMaxLength = 45;
    public const int SkinIdMaxLength = 64;
    public const int SkinWeaponMaxLength = 64;
    public const int SkinWorkshopIdMaxLength = 32;
    public const int SkinNameMaxLength = 100;
    public const int SkinTitleMaxLength = 300;
    public const int SkinLanguageMaxLength = 10;
    public const int SkinSourceMaxLength = 20;
    public const int SkinMinPrice = 1;
    public const int SkinMaxPrice = 100000;
    public const int SkinShotCount = 6;
    public const string SkinDefaultLanguage = "en";
    public const string SkinCommand = "!skin";
    public const string SkinThumbnailsFolder = "skins";
    public const string SkinThumbnailExtension = ".jpg";
    public const string SkinShotsFolder = "skin-shots";
    public const string SkinShotExtension = ".webp";
    public const string SkinDefaultAssetsUrl = "https://l4d2playstats.blob.core.windows.net/assets";
    public const string SkinBundledCatalogResource = "Modules.Skins.Data.skins.json";
    public const string SkinWorkshopUrl = "https://steamcommunity.com/sharedfiles/filedetails/?id=";
    public const string SkinCatalogHttpClient = "SkinCatalog";
    public const int SkinCatalogTimeoutInSeconds = 30;
    public const int SkinCatalogMaxBytes = 5 * 1024 * 1024;
    public const int SkinShopLockTimeoutInSeconds = 5;
    public const int SiteTimeGapStepInMinutes = 30;
    public const string SkinSourceShop = "shop";
    public const string SkinSourceGift = "gift";
    public const string SkinSourceSite = "site";
    public const string SkinSourceGame = "game";

    public const char TeamACode = 'A';
    public const char TeamBCode = 'B';
    public const string SkinStarsCacheKey = "skin_stars";
    public const string SkinAuthorRequestUrl = "https://github.com/altair-sossai/l4d2-zone-server-assets/issues/new";
    public const string SkinMeleePrefix = "weapon_melee_";
    public const string SteamIdPattern = @"^STEAM_\d:(\d):(\d+)$";
    public const string Steam3Pattern = @"^\[?U:\d:(\d+)]?$";
    public const string SteamCommunityIdPattern = @"^(\d{16,})$";
    public const string SteamProfileUrlPattern = @"^(?:https?:\/\/)?(?:www\.)?steamcommunity\.com\/profiles\/(\d{16,})\/?$";
    public const int PlayerDirectoryPageSize = 25;
    public const int PlayerDirectoryNames = 10;
    public const int PlayerNameRefreshBatchSize = 500;
    public const int SteamDataMaxAgeInHours = 24;
    public const int SteamDataInactiveMaxAgeInDays = 7;
    public const int SteamDataActivePlayerInDays = 30;

    public const int BackupDefaultIntervalInHours = 8;
    public const int BackupMinIntervalInHours = 1;
    public const int BackupMaxIntervalInHours = 168;
    public const int BackupDefaultKeep = 30;
    public const int BackupMinKeep = 1;
    public const int BackupMaxKeep = 1000;
    public const string BackupDefaultPrefix = "hub-backup";
    public const int BackupPrefixMaxLength = 60;
    public const string BackupPrefixPattern = "^[A-Za-z0-9][A-Za-z0-9._-]*$";
    public const string BackupFileTimeFormat = "yyyyMMdd-HHmmss";
    public const string BackupFileExtension = ".zip";
    public const string BackupFileNameFormat = "{0}-{1}{2}";
    public const int BackupHistorySize = 20;
    public const int BackupRetryInMinutes = 30;
    public const string BackupSecretMask = "••••••••";
    public const string BackupConnectionKeyPrefix = "AccountKey=";
    public const string BackupConnectionSignaturePrefix = "SharedAccessSignature=";
    public const char BackupConnectionSeparator = ';';
    public const string BackupContainerNamePattern = "^(?!.*--)[a-z0-9][a-z0-9-]{1,61}[a-z0-9]$";
    public const string BackupSignatureParameter = "sig=";
    public const string BackupNamePatternFormat = @"^{0}-\d{{8}}-\d{{6}}\.zip$";
    public static readonly string[] LiveChatBindPhrases = ["gogogo", "go go go", "back back", "back back back", "tank tank", "tank tank tank", "hit hit", "hit hit hit", "r"];
}
