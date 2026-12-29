using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Configurations;

public class ChampionshipGameLinkConfiguration : IEntityTypeConfiguration<ChampionshipGameLink>
{
    public void Configure(EntityTypeBuilder<ChampionshipGameLink> builder)
    {
        builder.Property(e => e.Url).HasMaxLength(AppConsts.RecordingLinkUrlMaxLength).IsRequired();
        builder.HasIndex(e => new { e.GameId, e.Order });
    }
}
