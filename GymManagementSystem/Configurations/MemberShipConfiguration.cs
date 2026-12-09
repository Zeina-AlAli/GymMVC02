using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(k => k.Id); 

            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.Ignore(c => c.Status);

            // Configure Relationship with Member
            builder.HasOne(ms => ms.Member)
                .WithMany(M => M.MemberPlans)
                .HasForeignKey(k => k.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Relationship with Plan
            builder.HasOne(Ms => Ms.Plan)
                .WithMany(P => P.PlanMembers)
                .HasForeignKey(k => k.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
