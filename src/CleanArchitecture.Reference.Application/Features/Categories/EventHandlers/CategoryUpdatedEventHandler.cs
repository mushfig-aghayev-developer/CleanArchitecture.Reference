using MediatR;
using Microsoft.Extensions.Logging;
using CleanArchitecture.Domain.Events;

namespace CleanArchitecture.Application.Features.Categories.EventHandlers
{
    public class CategoryUpdatedEventHandler : INotificationHandler<CategoryUpdatedEvent>
    {
        private readonly ILogger<CategoryUpdatedEventHandler> _logger;

        public CategoryUpdatedEventHandler(ILogger<CategoryUpdatedEventHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task Handle(CategoryUpdatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Domain Event: Category updated - Id: {CategoryId}, Name: {CategoryName}",
                notification.Category.Id,
                notification.Category.Name);

            return Task.CompletedTask;
        }
    }
}
