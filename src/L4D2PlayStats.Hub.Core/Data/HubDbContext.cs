using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.Administrators;
using L4D2PlayStats.Hub.Core.Modules.AntiCheat;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Campaigns;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.GameModes;
using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Notifications;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Core.Modules.Queue;
using L4D2PlayStats.Hub.Core.Modules.Seasons;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings;
using L4D2PlayStats.Hub.Core.Modules.Skins;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles;
using L4D2PlayStats.Hub.Core.Modules.Streams;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Data;

public class HubDbContext(DbContextOptions<HubDbContext> options, HubState? hubState = null) : DbContext(options)
{
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<Administrator> Administrators => Set<Administrator>();
    public DbSet<GameServer> GameServers => Set<GameServer>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<CampaignMap> CampaignMaps => Set<CampaignMap>();
    public DbSet<GameModeRule> GameModeRules => Set<GameModeRule>();
    public DbSet<GameConfiguration> GameConfigurations => Set<GameConfiguration>();
    public DbSet<StatisticsFile> StatisticsFiles => Set<StatisticsFile>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchPlayer> MatchPlayers => Set<MatchPlayer>();
    public DbSet<MatchRecordingLink> MatchRecordingLinks => Set<MatchRecordingLink>();
    public DbSet<PlayerProfile> PlayerProfiles => Set<PlayerProfile>();
    public DbSet<NameRequest> NameRequests => Set<NameRequest>();
    public DbSet<Punishment> Punishments => Set<Punishment>();
    public DbSet<SkinAuthor> SkinAuthors => Set<SkinAuthor>();
    public DbSet<AntiCheatAccessSetting> AntiCheatAccessSettings => Set<AntiCheatAccessSetting>();
    public DbSet<AntiCheatWhitelistPlayer> AntiCheatWhitelist => Set<AntiCheatWhitelistPlayer>();
    public DbSet<AntiCheatRequiredPlayer> AntiCheatRequired => Set<AntiCheatRequiredPlayer>();
    public DbSet<Championship> Championships => Set<Championship>();
    public DbSet<ChampionshipCampaign> ChampionshipCampaigns => Set<ChampionshipCampaign>();
    public DbSet<ChampionshipBroadcast> ChampionshipBroadcasts => Set<ChampionshipBroadcast>();
    public DbSet<ChampionshipGameLink> ChampionshipGameLinks => Set<ChampionshipGameLink>();
    public DbSet<ChampionshipStaffMember> ChampionshipStaff => Set<ChampionshipStaffMember>();
    public DbSet<ChampionshipAntiCheatExemption> ChampionshipAntiCheatExemptions => Set<ChampionshipAntiCheatExemption>();
    public DbSet<ChampionshipParticipant> ChampionshipParticipants => Set<ChampionshipParticipant>();
    public DbSet<ChampionshipTeam> ChampionshipTeams => Set<ChampionshipTeam>();
    public DbSet<ChampionshipTeamMember> ChampionshipTeamMembers => Set<ChampionshipTeamMember>();
    public DbSet<ChampionshipDraftPick> ChampionshipDraftPicks => Set<ChampionshipDraftPick>();
    public DbSet<ChampionshipStage> ChampionshipStages => Set<ChampionshipStage>();
    public DbSet<ChampionshipGroup> ChampionshipGroups => Set<ChampionshipGroup>();
    public DbSet<ChampionshipGroupTeam> ChampionshipGroupTeams => Set<ChampionshipGroupTeam>();
    public DbSet<ChampionshipSeries> ChampionshipSeries => Set<ChampionshipSeries>();
    public DbSet<ChampionshipGame> ChampionshipGames => Set<ChampionshipGame>();
    public DbSet<ChampionshipPenalty> ChampionshipPenalties => Set<ChampionshipPenalty>();
    public DbSet<ChampionshipDateProposal> ChampionshipDateProposals => Set<ChampionshipDateProposal>();
    public DbSet<ChampionshipLog> ChampionshipLogs => Set<ChampionshipLog>();
    public DbSet<ChampionshipJoinRequest> ChampionshipJoinRequests => Set<ChampionshipJoinRequest>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationRead> NotificationReads => Set<NotificationRead>();
    public DbSet<StreamChannel> StreamChannels => Set<StreamChannel>();
    public DbSet<QueueEntry> QueueEntries => Set<QueueEntry>();
    public DbSet<QueueStarter> QueueStarters => Set<QueueStarter>();
    public DbSet<QueueGame> QueueGames => Set<QueueGame>();
    public DbSet<Broadcast> Broadcasts => Set<Broadcast>();
    public DbSet<Clip> Clips => Set<Clip>();
    public DbSet<Abandon> Abandons => Set<Abandon>();
    public DbSet<Incident> Incidents => Set<Incident>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        var content = ChangesContent();
        var saved = base.SaveChanges(acceptAllChangesOnSuccess);

        if (content)
            hubState?.ContentChanged();

        return saved;
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var content = ChangesContent();
        var saved = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        if (content)
            hubState?.ContentChanged();

        return saved;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HubDbContext).Assembly);
    }

    private bool ChangesContent()
    {
        return hubState != null && ChangeTracker.Entries().Any(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted && ContentEntities.IsContent(entry.Metadata.ClrType));
    }
}
