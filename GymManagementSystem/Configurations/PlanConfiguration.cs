using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystem.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(s => s.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t => 
            {
                t.HasCheckConstraint("PlanDurationDays", "DurationDays between 1 and 365");
            });
        }
    }
}
