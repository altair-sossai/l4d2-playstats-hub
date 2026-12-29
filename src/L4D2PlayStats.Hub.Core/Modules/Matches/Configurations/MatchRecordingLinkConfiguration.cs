using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Configurations;

public class MatchRecordingLinkConfiguration : IEntityTypeConfiguration<MatchRecordingLink>
{
    public void Configure(EntityTypeBuilder<MatchRecordingLink> builder)
    {
        builder.Property(e => e.Url).HasMaxLength(AppConsts.RecordingLinkUrlMaxLength).IsRequired();
        builder.Property(e => e.Channel).HasMaxLength(AppConsts.RecordingLinkChannelMaxLength);
        builder.HasIndex(e => new { e.MatchId, e.Order });
        builder.HasOne<Match>().WithMany().HasForeignKey(e => e.MatchId).OnDelete(DeleteBehavior.Cascade);
    }
}
