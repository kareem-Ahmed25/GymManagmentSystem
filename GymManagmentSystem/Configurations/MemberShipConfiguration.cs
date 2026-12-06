using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class MemberShipConfiguration:IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Member)
                 .WithMany(x => x.MemberShipSubscriptions)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Plan)
               .WithMany(x => x.PlanSubscriptions)
               .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
