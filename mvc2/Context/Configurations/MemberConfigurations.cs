using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvc2.Entities;

namespace mvc2.Context.Configurations
{
    public class MemberConfigurations : GymUserConfigurations<Entities.Member>, IEntityTypeConfiguration<Entities.Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasColumnName("JoinDate")
            .HasDefaultValueSql("GetDate()");
            base.Configure(builder);
        }
    }
}
