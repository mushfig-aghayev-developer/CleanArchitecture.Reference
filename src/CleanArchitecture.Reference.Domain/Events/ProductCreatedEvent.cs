using CleanArchitecture.Domain.AggregateModels.ProductModels;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class ProductCreatedEvent : BaseDomainEvent
    {
        public Product Product { get; }

        public ProductCreatedEvent(Product product)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
        }
    }
}
