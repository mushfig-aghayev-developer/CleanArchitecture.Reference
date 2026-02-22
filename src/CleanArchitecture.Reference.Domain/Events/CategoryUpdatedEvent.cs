using CleanArchitecture.Domain.AggregateModels.CategoryModels;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class CategoryUpdatedEvent : BaseDomainEvent
    {
        public Category Category { get; }

        public CategoryUpdatedEvent(Category category)
        {
            Category = category ?? throw new ArgumentNullException(nameof(category));
        }
    }
}
