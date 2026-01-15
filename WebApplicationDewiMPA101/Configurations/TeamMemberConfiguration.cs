using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationDewiMPA101.Models;

namespace WebApplicationDewiMPA101.Configurations
{
    public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
    {
        public void Configure(EntityTypeBuilder<TeamMember> builder)
        {
            builder.Property(x => x.FirstName).IsRequired().HasMaxLength(256);
            builder.Property(x => x.LastName).IsRequired().HasMaxLength(256);
            builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.PositionId).IsRequired();

            builder.HasOne(x=>x.Position).WithMany(x=>x.TeamMembers).HasForeignKey(x=>x.PositionId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
