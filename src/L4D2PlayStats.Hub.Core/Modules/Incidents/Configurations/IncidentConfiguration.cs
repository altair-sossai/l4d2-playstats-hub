using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Configurations;

public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("Incidents");
        builder.Property(e => e.Name).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.Map).HasMaxLength(AppConsts.MapNameMaxLength);
        builder.Property(e => e.RevokedByName).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.RevocationReason).HasMaxLength(AppConsts.PenaltyRevocationReasonMaxLength);
        builder.HasIndex(e => new { e.CommunityId, e.Kind, e.HappenedAtUtc });
        builder.HasIndex(e => new { e.Kind, e.HappenedAtUtc });
        builder.HasOne(e => e.GameServer).WithMany().HasForeignKey(e => e.GameServerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Clip).WithMany().HasForeignKey(e => e.ClipId).OnDelete(DeleteBehavior.SetNull);
    }
}
