using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts.Configurations;

public class BroadcastMarkConfiguration : IEntityTypeConfiguration<BroadcastMark>
{
    public void Configure(EntityTypeBuilder<BroadcastMark> builder)
    {
        builder.ToTable("BroadcastMarks");
        builder.HasIndex(e => new { e.BroadcastId, e.CapturedAtUtc });
    }
}
