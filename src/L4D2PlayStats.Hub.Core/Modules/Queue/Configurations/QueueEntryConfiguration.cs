using L4D2PlayStats.Hub.Core.Modules.Servers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Queue.Configurations;

public class QueueEntryConfiguration : IEntityTypeConfiguration<QueueEntry>
{
    public void Configure(EntityTypeBuilder<QueueEntry> builder)
    {
        builder.ToTable("QueueEntries");
        builder.HasIndex(e => e.CommunityId).IsUnique();
        builder.HasIndex(e => e.GameServerId);
        builder.HasOne<GameServer>().WithMany().HasForeignKey(e => e.GameServerId).OnDelete(DeleteBehavior.Cascade);
    }
}
