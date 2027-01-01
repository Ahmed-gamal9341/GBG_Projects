using EstateFlow.src.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstateFlow.src.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.UserId);
            builder.Property(u => u.UserId)
                .HasMaxLength(20);

            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Ignore(u => u.Permissions);
            builder.Ignore(u => u.CanBeSuspended);

            builder.HasDiscriminator<string>("Role")
                .HasValue<SystemAdmin>("SystemAdmin")
                .HasValue<Owner>("Owner")
                .HasValue<Buyer>("Buyer");

            builder.Property<string>("Role")
                .HasMaxLength(20);
        }
    }
}