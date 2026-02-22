using CleanArchitecture.Domain.AggregateModels.CategoryModels;
using CleanArchitecture.Domain.Events;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.ValueObjects;

namespace CleanArchitecture.Domain.AggregateModels.ProductModels
{
    public class Product : BaseEntity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public Money Price { get; private set; } = null!;
        public string? ProductPicture { get; private set; }
        public int StockQuantity { get; private set; }
        public bool IsActive { get; private set; } = true;
        public string? SKU { get; private set; }

        public int CategoryId { get; private set; }
        public virtual Category Category { get; private set; } = null!;

        protected Product() { }

        public Product(string name, string description, decimal price, int categoryId, 
            int stockQuantity = 0, string? sku = null, string? productPicture = null)
        {
            SetName(name);
            SetDescription(description);
            SetPrice(new Money(price, "USD"));
            SetCategory(categoryId);
            StockQuantity = stockQuantity;
            SKU = sku;
            ProductPicture = productPicture;

            AddDomainEvent(new ProductCreatedEvent(this));
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name cannot be empty");

            if (name.Length > 500)
                throw new DomainException("Product name cannot exceed 500 characters");

            Name = name;
        }

        public void SetDescription(string description)
        {
            Description = description ?? string.Empty;
        }

        public void SetPrice(decimal price)
        {
            Price = new Money(price, "USD");
        }

        public void SetPrice(Money price)
        {
            Price = price ?? throw new DomainException("Product price cannot be null");
        }

        public void SetProductPicture(string? picture)
        {
            ProductPicture = picture;
        }

        public void SetCategory(int categoryId)
        {
            if (categoryId <= 0)
                throw new DomainException("Invalid category");

            CategoryId = categoryId;
        }

        public void UpdateStock(int quantity)
        {
            if (StockQuantity + quantity < 0)
                throw new DomainException("Insufficient stock");

            StockQuantity += quantity;

            if (StockQuantity == 0)
                AddDomainEvent(new ProductOutOfStockEvent(this));
        }

        public void SetStock(int quantity)
        {
            if (quantity < 0)
                throw new DomainException("Stock quantity cannot be negative");

            StockQuantity = quantity;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Update(string name, string description, decimal price, int categoryId, 
            int? stockQuantity = null, string? sku = null, string? productPicture = null)
        {
            SetName(name);
            SetDescription(description);
            SetPrice(new Money(price, "USD"));
            SetCategory(categoryId);
            
            if (stockQuantity.HasValue)
                SetStock(stockQuantity.Value);
            
            SKU = sku ?? SKU;
            ProductPicture = productPicture ?? ProductPicture;

            AddDomainEvent(new ProductUpdatedEvent(this));
        }
    }
}
