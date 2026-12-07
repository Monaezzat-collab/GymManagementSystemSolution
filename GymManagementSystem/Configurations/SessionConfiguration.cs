using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t => {
                t.HasCheckConstraint("SessionCapacity", "Capacity between 1 and 25");
                t.HasCheckConstraint("SessionEndDAte", "EndDate > StartDate");

            });

            builder.HasOne(s=>s.Trainer)
                .WithMany(ts=>ts.TrainerSessions)
                .HasForeignKey(s => s.TrainerId) //EFCore Knows by convention
                .OnDelete(DeleteBehavior.Restrict); //SoftDelete
        }

       
    }
}
