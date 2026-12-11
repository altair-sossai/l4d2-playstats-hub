using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Configurations;

public class ChampionshipStaffMemberConfiguration : IEntityTypeConfiguration<ChampionshipStaffMember>
{
    public void Configure(EntityTypeBuilder<ChampionshipStaffMember> builder)
    {
        builder.HasIndex(e => new { e.ChampionshipId, e.CommunityId }).IsUnique();
        builder.HasIndex(e => e.CommunityId);
    }
}
