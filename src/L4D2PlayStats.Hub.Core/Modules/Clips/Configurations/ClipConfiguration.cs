using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Configurations;

public class ClipConfiguration : IEntityTypeConfiguration<Clip>
{
    public void Configure(EntityTypeBuilder<Clip> builder)
    {
        builder.ToTable("Clips");
        builder.Property(e => e.Name).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.Description).HasMaxLength(AppConsts.ClipDescriptionMaxLength);
        builder.Property(e => e.Map).HasMaxLength(AppConsts.MapNameMaxLength);
        builder.Property(e => e.Campaign).HasMaxLength(AppConsts.CampaignNameMaxLength);
        builder.Property(e => e.ConfigurationName).HasMaxLength(AppConsts.ConfigurationNameMaxLength);
        builder.HasIndex(e => new { e.CommunityId, e.MomentAtUtc });
        builder.HasIndex(e => new { e.PublishedAtUtc, e.MomentAtUtc });
        builder.HasIndex(e => new { e.Prepared, e.ReadyAtUtc });
        builder.HasOne(e => e.Broadcast).WithMany().HasForeignKey(e => e.BroadcastId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.Players).WithOne().HasForeignKey(e => e.ClipId).OnDelete(DeleteBehavior.Cascade);
    }
}
