using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Configurations;

public class NameRequestConfiguration : IEntityTypeConfiguration<NameRequest>
{
    public void Configure(EntityTypeBuilder<NameRequest> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(AppConsts.ForcedNameMaxLength).IsRequired();
        builder.HasIndex(e => new { e.CommunityId, e.Status });
        builder.HasIndex(e => new { e.Status, e.CreatedAtUtc });
    }
}
