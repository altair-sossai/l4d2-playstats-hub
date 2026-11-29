using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Configurations;

public class BanReportVoteConfiguration : IEntityTypeConfiguration<BanReportVote>
{
    public void Configure(EntityTypeBuilder<BanReportVote> builder)
    {
        builder.ToTable("BanReportVotes");
        builder.HasIndex(e => new { e.ReportId, e.VoterId }).IsUnique();
    }
}
