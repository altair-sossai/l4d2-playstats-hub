using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Configurations;

public class AbandonConfiguration : IEntityTypeConfiguration<Abandon>
{
    public void Configure(EntityTypeBuilder<Abandon> builder)
    {
        builder.ToTable("Abandons");
        builder.Property(e => e.Name).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.Map).HasMaxLength(AppConsts.MapNameMaxLength);
        builder.Property(e => e.RevokedByName).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.RevocationReason).HasMaxLength(AppConsts.PenaltyRevocationReasonMaxLength);
        builder.HasIndex(e => new { e.CommunityId, e.Status, e.LeftAtUtc });
        builder.HasIndex(e => e.LeftAtUtc);
        builder.HasOne(e => e.GameServer).WithMany().HasForeignKey(e => e.GameServerId).OnDelete(DeleteBehavior.Cascade);
    }
}
