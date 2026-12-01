using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations;

public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(n => n.Name)
            .HasColumnType("VARCHAR")
            .HasMaxLength(50);

        builder.Property(e => e.Email)
            .HasColumnType("VARCHAR")
            .HasMaxLength(100);

        builder.Property(e => e.Phone)
            .HasColumnType("VARCHAR")
            .HasMaxLength(11);

        builder.HasIndex(e => e.Email).IsUnique();
        builder.HasIndex(e => e.Phone).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CHK_PhoneFormat", "Len(Phone)=11 AND (Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '010%' OR Phone LIKE '015%')");
            t.HasCheckConstraint("CHK_EmailFormat", "Email LIKE '_%@_%._%'");
        });

        builder.ComplexProperty(A => A.Address);


        
    }
}
