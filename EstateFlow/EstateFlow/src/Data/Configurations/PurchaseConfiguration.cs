using EstateFlow.src.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstateFlow.src.Data.Configurations
{
    public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
    {
        public void Configure(EntityTypeBuilder<Purchase> builder)
        {
            builder.ToTable("Purchases", table =>
            {
                table.HasCheckConstraint("CK_Purchases_Amount_Positive", "[Amount] > 0");
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.PropertyId)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(p => p.BuyerId)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(p => p.Amount)
                .HasPrecision(18, 2);

            builder.Property(p => p.PurchasedAt)
                .IsRequired();

            builder.HasQueryFilter(p => !p.Property.IsDeleted);

            builder.HasOne(p => p.Property)
                .WithMany(prop => prop.Purchases)
                .HasForeignKey(p => p.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Buyer)
                .WithMany(b => b.Purchases)
                .HasForeignKey(p => p.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}