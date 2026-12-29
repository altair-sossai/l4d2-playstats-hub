using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Configurations;

public class BanReportConfiguration : IEntityTypeConfiguration<BanReport>
{
    public void Configure(EntityTypeBuilder<BanReport> builder)
    {
        builder.ToTable("BanReports");
        builder.Property(e => e.Name).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.Reason).HasMaxLength(AppConsts.BanReportReasonMaxLength).IsRequired();
        builder.Property(e => e.RequestedByName).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.BanReason).HasMaxLength(AppConsts.BanReasonMaxLength);
        builder.Property(e => e.OpenedByName).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.ClosedByName).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.Property(e => e.Decision).HasMaxLength(AppConsts.BanReportDecisionMaxLength);
        builder.HasIndex(e => e.OpenCommunityId).IsUnique();
        builder.HasIndex(e => new { e.Status, e.CreatedAtUtc });
        builder.HasIndex(e => new { e.RequestedBy, e.Status });
        builder.HasOne(e => e.Clip).WithMany().HasForeignKey(e => e.ClipId).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(e => e.Votes).WithOne().HasForeignKey(e => e.ReportId).OnDelete(DeleteBehavior.Cascade);
    }
}
