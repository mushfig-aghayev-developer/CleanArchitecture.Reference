using Microsoft.EntityFrameworkCore;
using CleanArchitecture.Application.Features.Products.Queries;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.AggregateModels.ProductModels;
using CleanArchitecture.Infrastructure.Context;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class ProductRepository : RepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Product?> GetProductByIdWithCategoryAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync(cancellationToken);
        }

        public async Task<(IReadOnlyList<Product> Products, int TotalCount)> GetProductsAsync(
            GetProductsQuery query,
            CancellationToken cancellationToken = default)
        {
            var productsQuery = _dbSet
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                var searchTerm = query.SearchTerm.ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm));
            }

            if (query.CategoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == query.CategoryId.Value);
            }

            if (query.MinPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price.Amount >= query.MinPrice.Value);
            }

            if (query.MaxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.Price.Amount <= query.MaxPrice.Value);
            }

            if (query.IsActive.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.IsActive == query.IsActive.Value);
            }

            var totalCount = await productsQuery.CountAsync(cancellationToken);

            productsQuery = query.SortBy?.ToLower() switch
            {
                "name" => query.SortDescending 
                    ? productsQuery.OrderByDescending(p => p.Name) 
                    : productsQuery.OrderBy(p => p.Name),
                "price" => query.SortDescending 
                    ? productsQuery.OrderByDescending(p => p.Price.Amount) 
                    : productsQuery.OrderBy(p => p.Price.Amount),
                "createdat" => query.SortDescending 
                    ? productsQuery.OrderByDescending(p => p.CreatedAt) 
                    : productsQuery.OrderBy(p => p.CreatedAt),
                _ => productsQuery.OrderByDescending(p => p.CreatedAt)
            };

            var products = await productsQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return (products, totalCount);
        }

        public async Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            var term = searchTerm.ToLower();
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Name.ToLower().Contains(term) || 
                           p.Description.ToLower().Contains(term))
                .ToListAsync(cancellationToken);
        }
    }
}
