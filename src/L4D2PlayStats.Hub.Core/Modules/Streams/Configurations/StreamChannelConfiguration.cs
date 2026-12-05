using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Configurations;

public class StreamChannelConfiguration : IEntityTypeConfiguration<StreamChannel>
{
    public void Configure(EntityTypeBuilder<StreamChannel> builder)
    {
        builder.ToTable("StreamChannels");
        builder.Property(e => e.Channel).HasMaxLength(AppConsts.StreamChannelMaxLength);
        builder.Property(e => e.RequestedChannel).HasMaxLength(AppConsts.StreamChannelMaxLength);
        builder.Property(e => e.RefusedChannel).HasMaxLength(AppConsts.StreamChannelMaxLength);
        builder.Property(e => e.RefusalReason).HasMaxLength(AppConsts.StreamChannelReasonMaxLength);
        builder.HasIndex(e => new { e.CommunityId, e.Platform }).IsUnique();
        builder.HasIndex(e => new { e.Platform, e.Channel });
        builder.HasIndex(e => new { e.Platform, e.RequestedChannel });
        builder.HasIndex(e => new { e.Request, e.RequestedAtUtc });
    }
}
