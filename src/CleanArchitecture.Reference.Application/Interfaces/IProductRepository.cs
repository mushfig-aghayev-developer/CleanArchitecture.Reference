using CleanArchitecture.Application.Features.Products.Queries;
using CleanArchitecture.Domain.AggregateModels.ProductModels;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetProductByIdWithCategoryAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<Product> Products, int TotalCount)> GetProductsAsync(
            GetProductsQuery query, 
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default);
    }
}
