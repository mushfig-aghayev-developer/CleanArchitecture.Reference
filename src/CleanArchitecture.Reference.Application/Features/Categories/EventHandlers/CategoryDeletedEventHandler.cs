using MediatR;
using Microsoft.Extensions.Logging;
using CleanArchitecture.Domain.Events;

namespace CleanArchitecture.Application.Features.Categories.EventHandlers
{
    public class CategoryDeletedEventHandler : INotificationHandler<CategoryDeletedEvent>
    {
        private readonly ILogger<CategoryDeletedEventHandler> _logger;

        public CategoryDeletedEventHandler(ILogger<CategoryDeletedEventHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task Handle(CategoryDeletedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogWarning(
                "Domain Event: Category deleted - Id: {CategoryId}, Name: {CategoryName}",
                notification.CategoryId,
                notification.CategoryName);

            return Task.CompletedTask;
        }
    }
}
