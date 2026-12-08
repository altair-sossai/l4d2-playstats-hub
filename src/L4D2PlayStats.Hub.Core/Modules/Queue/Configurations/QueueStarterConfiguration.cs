using L4D2PlayStats.Hub.Core.Modules.Servers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Queue.Configurations;

public class QueueStarterConfiguration : IEntityTypeConfiguration<QueueStarter>
{
    public void Configure(EntityTypeBuilder<QueueStarter> builder)
    {
        builder.ToTable("QueueStarters");
        builder.HasIndex(e => new { e.GameServerId, e.CommunityId }).IsUnique();
        builder.HasOne<GameServer>().WithMany().HasForeignKey(e => e.GameServerId).OnDelete(DeleteBehavior.Cascade);
    }
}
