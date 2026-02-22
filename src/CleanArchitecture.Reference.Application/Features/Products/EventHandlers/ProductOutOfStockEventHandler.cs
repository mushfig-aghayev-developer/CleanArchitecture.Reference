using MediatR;
using Microsoft.Extensions.Logging;
using CleanArchitecture.Domain.Events;

namespace CleanArchitecture.Application.Features.Products.EventHandlers
{
    public class ProductOutOfStockEventHandler : INotificationHandler<ProductOutOfStockEvent>
    {
        private readonly ILogger<ProductOutOfStockEventHandler> _logger;

        public ProductOutOfStockEventHandler(ILogger<ProductOutOfStockEventHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task Handle(ProductOutOfStockEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogWarning(
                "Domain Event: Product out of stock - Id: {ProductId}, Name: {ProductName}, SKU: {SKU}",
                notification.Product.Id,
                notification.Product.Name,
                notification.Product.SKU);

            return Task.CompletedTask;
        }
    }
}
