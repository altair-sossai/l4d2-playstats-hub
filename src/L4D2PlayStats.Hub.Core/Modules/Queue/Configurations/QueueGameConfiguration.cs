using L4D2PlayStats.Hub.Core.Modules.Servers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Queue.Configurations;

public class QueueGameConfiguration : IEntityTypeConfiguration<QueueGame>
{
    public void Configure(EntityTypeBuilder<QueueGame> builder)
    {
        builder.ToTable("QueueGames");
        builder.HasKey(e => e.GameServerId);
        builder.Property(e => e.GameServerId).ValueGeneratedNever();
        builder.HasOne<GameServer>().WithMany().HasForeignKey(e => e.GameServerId).OnDelete(DeleteBehavior.Cascade);
    }
}
