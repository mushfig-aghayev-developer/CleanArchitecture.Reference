using CleanArchitecture.Domain.AggregateModels.ProductModels;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class ProductOutOfStockEvent : BaseDomainEvent
    {
        public Product Product { get; }

        public ProductOutOfStockEvent(Product product)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
        }
    }
}
