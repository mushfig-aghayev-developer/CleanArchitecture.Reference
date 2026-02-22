using MediatR;
using Microsoft.Extensions.Logging;
using CleanArchitecture.Domain.Events;

namespace CleanArchitecture.Application.Features.Categories.EventHandlers
{
    public class CategoryCreatedEventHandler : INotificationHandler<CategoryCreatedEvent>
    {
        private readonly ILogger<CategoryCreatedEventHandler> _logger;

        public CategoryCreatedEventHandler(ILogger<CategoryCreatedEventHandler> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task Handle(CategoryCreatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Domain Event: Category created - Id: {CategoryId}, Name: {CategoryName}",
                notification.Category.Id,
                notification.Category.Name);

            return Task.CompletedTask;
        }
    }
}
