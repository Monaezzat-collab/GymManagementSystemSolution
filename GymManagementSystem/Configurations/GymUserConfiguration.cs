using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser //Member or trainer
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(m => m.Name)
                .IsRequired()
                .HasColumnType("varchar")
                .HasMaxLength(50);


            builder.Property(m => m.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.Property(m => m.Email)
                .IsRequired()
                .HasColumnType("varchar")
                .HasMaxLength(100);

            

            //Add constraints on TABLE Not On specific Property
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CheckEmail", "Email Like '_%@_%._%'");
                t.HasCheckConstraint("CheckPhone",
                    "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
            });

            //default index type >> NonUnique, NonClustered
            builder.HasIndex(m => m.Email)
                .IsUnique();

            builder.HasIndex(m => m.Phone)
                .IsUnique();

            builder.ComplexProperty(m => m.Address);

        }
    }
}
