using MediatR;
using Microsoft.Extensions.Logging;
using CleanArchitecture.Domain.Events;

namespace CleanArchitecture.Application.Features.Products.EventHandlers
{
    public class ProductCreatedEventHandler : INotificationHandler<ProductCreatedEvent>
    {
        private readonly ILogger<ProductCreatedEventHandler> _logger;

        public ProductCreatedEventHandler(ILogger<ProductCreatedEventHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Domain Event: Product created - Id: {ProductId}, Name: {ProductName}, Price: {Price} {Currency}",
                notification.Product.Id,
                notification.Product.Name,
                notification.Product.Price.Amount,
                notification.Product.Price.Currency);

            return Task.CompletedTask;
        }
    }
}
