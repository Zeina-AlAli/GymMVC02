using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Chk_Session_Capacity", "Capacity BETWEEN 1 AND 25");
                t.HasCheckConstraint("CHK_EndDate", "EndDate > StartDate");
            });

            // Configure RelationShip
            builder.HasOne(t => t.SessionTrainer)
                .WithMany(t => t.TrainerSessions)
                .HasForeignKey(k => k.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
           

        }
    }
}
