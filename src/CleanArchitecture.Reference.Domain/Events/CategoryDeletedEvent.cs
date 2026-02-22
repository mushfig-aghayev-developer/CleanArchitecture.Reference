using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Events
{
    public class CategoryDeletedEvent : BaseDomainEvent
    {
        public int CategoryId { get; }
        public string CategoryName { get; }

        public CategoryDeletedEvent(int categoryId, string categoryName)
        {
            CategoryId = categoryId;
            CategoryName = categoryName ?? throw new ArgumentNullException(nameof(categoryName));
        }
    }
}
