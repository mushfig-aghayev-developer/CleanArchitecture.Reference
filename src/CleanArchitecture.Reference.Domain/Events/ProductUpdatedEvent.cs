using CleanArchitecture.Domain.AggregateModels.ProductModels;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class ProductUpdatedEvent : BaseDomainEvent
    {
        public Product Product { get; }

        public ProductUpdatedEvent(Product product)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
        }
    }
}
