using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystem.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(t => t.HasCheckConstraint("DurationDays_CHK", "DurationDays BETWEEN 1 AND 365"));
            builder.Property(p => p.Price)
                .HasPrecision(18, 2);
        }
    }
}
