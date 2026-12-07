using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberConfiguration:GymUserConfiguration<Member> , IEntityTypeConfiguration<Member>
    {
        //if you add another configure without base.configure
        //>> gymUserConfigure will be hide
        public new  void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder); //will call baseConfigure then add yours
            builder.HasKey(m=>m.Id);

         

            builder.Property(m => m.CreatedAt).HasColumnName("JoinDate")
                .HasDefaultValueSql("GETDATE()");

            builder.ComplexProperty(m => m.Address);


        }
    }
}
