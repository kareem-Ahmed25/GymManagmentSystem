using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);


            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");


            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("GETDATE()");


        }
    }
}
