using CleanArchitecture.Domain.AggregateModels.CategoryModels;

namespace CleanArchitecture.Application.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<Category?> GetCategoryByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Category>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default);
        Task<Category?> GetCategoryWithProductsAsync(int id, CancellationToken cancellationToken = default);
    }
}
