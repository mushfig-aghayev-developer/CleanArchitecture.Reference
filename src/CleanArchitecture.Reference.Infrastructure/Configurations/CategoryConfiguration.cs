using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CleanArchitecture.Domain.AggregateModels.CategoryModels;

namespace CleanArchitecture.Infrastructure.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.Id);

            builder.Ignore(c => c.DomainEvents);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.Description)
                .HasMaxLength(1000);

            builder.Property(c => c.ImageUrl)
                .HasMaxLength(500);

            builder.Property(c => c.IsActive)
                .HasDefaultValue(true);

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.IsDeleted)
                .HasDefaultValue(false);

            builder.HasIndex(c => c.Name).IsUnique();
            builder.HasIndex(c => c.IsActive);

            builder.HasData(
                new { Id = 1, Name = "Electronics", Description = "Electronic devices and accessories", IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2024, 1, 1) },
                new { Id = 2, Name = "Clothing", Description = "Apparel and fashion items", IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2024, 1, 1) },
                new { Id = 3, Name = "Books", Description = "Books and reading materials", IsActive = true, IsDeleted = false, CreatedAt = new DateTime(2024, 1, 1) }
            );
        }
    }
}
