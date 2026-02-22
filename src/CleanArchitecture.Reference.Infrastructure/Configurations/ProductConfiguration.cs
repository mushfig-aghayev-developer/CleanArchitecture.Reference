using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CleanArchitecture.Domain.AggregateModels.ProductModels;
using CleanArchitecture.Domain.ValueObjects;

namespace CleanArchitecture.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);

            builder.Ignore(p => p.DomainEvents);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.Description)
                .HasMaxLength(2000);

            builder.Property(p => p.SKU)
                .HasMaxLength(50);

            builder.Property(p => p.ProductPicture)
                .HasMaxLength(500);

            builder.OwnsOne(p => p.Price, price =>
            {
                price.Property(m => m.Amount)
                    .HasPrecision(18, 2)
                    .HasColumnName("Price");
                price.Property(m => m.Currency)
                    .HasMaxLength(3)
                    .HasColumnName("PriceCurrency");
            });

            builder.Property(p => p.StockQuantity)
                .HasDefaultValue(0);

            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.IsDeleted)
                .HasDefaultValue(false);

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.Name);
            builder.HasIndex(p => p.CategoryId);
            builder.HasIndex(p => p.SKU).IsUnique().HasFilter("[SKU] IS NOT NULL");
            builder.HasIndex(p => p.IsActive);
        }
    }
}
