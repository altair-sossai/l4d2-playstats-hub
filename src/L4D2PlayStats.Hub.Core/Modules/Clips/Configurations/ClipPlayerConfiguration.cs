using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Configurations;

public class ClipPlayerConfiguration : IEntityTypeConfiguration<ClipPlayer>
{
    public void Configure(EntityTypeBuilder<ClipPlayer> builder)
    {
        builder.ToTable("ClipPlayers");
        builder.Property(e => e.Name).HasMaxLength(AppConsts.LivePlayerNameMaxLength);
        builder.HasIndex(e => e.CommunityId);
    }
}
