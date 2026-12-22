using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvc2.Entities;

namespace mvc2.Context.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShips>
    {
        public void Configure(EntityTypeBuilder<MemberShips> builder)
        {
            builder.HasKey(E => E.Id);
            builder.Property(X => X.CreatedAt)
                        .HasDefaultValueSql("GetDate()");
        }
    }
}
