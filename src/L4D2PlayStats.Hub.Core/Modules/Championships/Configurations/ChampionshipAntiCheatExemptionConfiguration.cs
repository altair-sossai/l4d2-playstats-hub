using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Configurations;

public class ChampionshipAntiCheatExemptionConfiguration : IEntityTypeConfiguration<ChampionshipAntiCheatExemption>
{
    public void Configure(EntityTypeBuilder<ChampionshipAntiCheatExemption> builder)
    {
        builder.HasIndex(e => new { e.ChampionshipId, e.CommunityId }).IsUnique();
    }
}
