using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Configurations;

public class ChampionshipBroadcastConfiguration : IEntityTypeConfiguration<ChampionshipBroadcast>
{
    public void Configure(EntityTypeBuilder<ChampionshipBroadcast> builder)
    {
        builder.Property(e => e.Title).HasMaxLength(AppConsts.ChampionshipBroadcastTitleMaxLength).IsRequired();
        builder.Property(e => e.Url).HasMaxLength(AppConsts.ChampionshipUrlMaxLength).IsRequired();
        builder.HasIndex(e => new { e.ChampionshipId, e.Order });
    }
}
