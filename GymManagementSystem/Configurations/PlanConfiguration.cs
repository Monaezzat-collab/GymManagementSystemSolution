using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;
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
        #region Seed Data
        builder.HasData(
                new Plan
                {
            Id = 1,
                    Name = PlanName.Basic,
                    Description = "Access to gym floor and basic equipment during standard hours.",
                    DurationDays = 30,
                    Price = 300m,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Plan
                {
        Id = 2,
                    Name = PlanName.Premium,
                    Description = "Gym access plus group classes and locker usage.",
                    DurationDays = 90,
                    Price = 800m,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Plan
                {
                    Id = 3,
                    Name = PlanName.Premium,
                    Description = "Full access including classes, sauna, and personal trainer sessions.",
                    DurationDays = 180,
                    Price = 1500m,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Plan
                {
                    Id = 4,
                    Name = PlanName.Basic,
                    Description = "Unlimited all-inclusive access with priority booking and private training.",
                    DurationDays = 365,
                    Price = 2800m,
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );
            #endregion
        }

    }
}
