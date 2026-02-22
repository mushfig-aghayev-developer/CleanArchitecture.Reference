using CleanArchitecture.Domain.AggregateModels.ProductModels;
using CleanArchitecture.Domain.Events;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.AggregateModels.CategoryModels
{
    public class Category : BaseEntity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string? ImageUrl { get; private set; }
        public bool IsActive { get; private set; } = true;

        private readonly List<Product> _products = new();
        public virtual IReadOnlyCollection<Product> Products => _products.AsReadOnly();

        protected Category() { }

        public Category(string name, string description, string? imageUrl = null)
        {
            SetName(name);
            SetDescription(description);
            ImageUrl = imageUrl;

            AddDomainEvent(new CategoryCreatedEvent(this));
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Category name cannot be empty");

            if (name.Length > 200)
                throw new DomainException("Category name cannot exceed 200 characters");

            Name = name;
        }

        public void SetDescription(string description)
        {
            Description = description ?? string.Empty;
        }

        public void SetImageUrl(string? imageUrl)
        {
            ImageUrl = imageUrl;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void AddProduct(Product product)
        {
            if (product == null)
                throw new DomainException("Product cannot be null");

            _products.Add(product);
        }

        public void RemoveProduct(Product product)
        {
            _products.Remove(product);
        }

        public void Update(string name, string description, string? imageUrl = null)
        {
            SetName(name);
            SetDescription(description);
            ImageUrl = imageUrl ?? ImageUrl;

            AddDomainEvent(new CategoryUpdatedEvent(this));
        }
    }
}
