using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts.Configurations;

public class BroadcastConfiguration : IEntityTypeConfiguration<Broadcast>
{
    public void Configure(EntityTypeBuilder<Broadcast> builder)
    {
        builder.ToTable("Broadcasts");
        builder.Property(e => e.ServerName).HasMaxLength(AppConsts.GameServerNameMaxLength).IsRequired();
        builder.Property(e => e.VideoId).HasMaxLength(AppConsts.BroadcastVideoIdMaxLength).IsRequired();
        builder.HasIndex(e => new { e.GameServerId, e.VideoId }).IsUnique();
        builder.HasOne(e => e.GameServer).WithMany().HasForeignKey(e => e.GameServerId).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(e => e.Marks).WithOne().HasForeignKey(e => e.BroadcastId).OnDelete(DeleteBehavior.Cascade);
    }
}
