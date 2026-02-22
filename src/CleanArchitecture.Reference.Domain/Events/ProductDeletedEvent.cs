using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class ProductDeletedEvent : BaseDomainEvent
    {
        public int ProductId { get; }
        public string ProductName { get; }

        public ProductDeletedEvent(int productId, string productName)
        {
            ProductId = productId;
            ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        }
    }
}
