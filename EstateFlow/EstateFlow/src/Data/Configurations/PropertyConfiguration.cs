using EstateFlow.src.Models.Properties;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstateFlow.src.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("Properties", table =>
            {
                table.HasCheckConstraint("CK_Properties_TotalCost_Positive", "[TotalCost] > 0");
                table.HasCheckConstraint("CK_Properties_AmountSpent_Range", "[AmountSpent] >= 0 AND [AmountSpent] <= [TotalCost]");
            });

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id)
                .HasMaxLength(30);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Address)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.TotalCost)
                .HasPrecision(18, 2);

            builder.Property(p => p.AmountSpent)
                .HasPrecision(18, 2);

            builder.Ignore(p => p.Remaining);

            builder.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(p => p.IsDeleted)
                .HasDefaultValue(false);

            builder.HasQueryFilter(p => !p.IsDeleted);

            builder.HasDiscriminator<string>("PropertyType")
                .HasValue<Apartment>("Apartment")
                .HasValue<Villa>("Villa")
                .HasValue<Duplex>("Duplex")
                .HasValue<Penthouse>("Penthouse")
                .HasValue<Office>("Office")
                .HasValue<RetailShop>("RetailShop");

            builder.Property<string>("PropertyType")
                .HasMaxLength(20);

            builder.HasOne(p => p.Developer)
                .WithMany(d => d.Properties)
                .HasForeignKey(p => p.DeveloperId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Owner)
                .WithMany(o => o.Properties)
                .HasForeignKey(p => p.OwnerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(p => p.Purchases)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(p => p.Name);
            builder.HasIndex(p => new { p.Status, p.IsDeleted });
        }
    }
}