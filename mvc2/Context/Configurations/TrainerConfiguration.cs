using Microsoft.EntityFrameworkCore;
using mvc2.Entities;

namespace mvc2.Context.Configurations
{
    public class TrainerConfiguration : GymUserConfigurations<Entities.Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public  new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(X => X.CreatedAt)
                            .HasColumnName("HireDate")
                            .HasDefaultValueSql("GetDate()");
            base.Configure(builder);

        }
    }
}
