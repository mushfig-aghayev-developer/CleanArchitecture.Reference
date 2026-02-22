using CleanArchitecture.Domain.AggregateModels.CategoryModels;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class CategoryCreatedEvent : BaseDomainEvent
    {
        public Category Category { get; }

        public CategoryCreatedEvent(Category category)
        {
            Category = category ?? throw new ArgumentNullException(nameof(category));
        }
    }
}
