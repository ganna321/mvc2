using Microsoft.EntityFrameworkCore;

namespace mvc2.Context.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : Entities.GymUser
    {
        public new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("VarChar")
                .HasMaxLength(50);
            builder.Property(X => X.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);
            builder.Property(X => X.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            builder.ComplexProperty(X => X.Address);
            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GymUser_EmailCheck", "Email like '%@%.com'");
                T.HasCheckConstraint("GymUser_PhoneCheck","Len(Phone) =11 AND (Phone Like'010%' OR Phone like'011%' OR Phone like'012%') OR Phone like'015%'");
            });
        }
    }
}
