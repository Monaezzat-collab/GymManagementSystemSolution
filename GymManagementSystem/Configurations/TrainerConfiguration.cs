using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);


            builder.HasKey(t => t.Id);
            builder.Property(t => t.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.CreatedAt)
              .HasDefaultValueSql("GETDATE()");

        }
    }
}
