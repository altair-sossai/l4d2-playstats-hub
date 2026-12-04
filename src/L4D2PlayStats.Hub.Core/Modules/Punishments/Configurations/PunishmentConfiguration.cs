using L4D2PlayStats.Hub.Core.Modules.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Punishments.Configurations;

public class PunishmentConfiguration : IEntityTypeConfiguration<Punishment>
{
    public void Configure(EntityTypeBuilder<Punishment> builder)
    {
        builder.Property(e => e.Reason).HasMaxLength(AppConsts.PunishmentReasonMaxLength);
        builder.Property(e => e.RemovalReason).HasMaxLength(AppConsts.PunishmentReasonMaxLength);
        builder.HasIndex(e => new { e.CommunityId, e.AppliesAtUtc });
        builder.HasIndex(e => new { e.Status, e.AppliesAtUtc });
        builder.HasOne<Match>().WithMany().HasForeignKey(e => e.MatchId).OnDelete(DeleteBehavior.SetNull);
    }
}
