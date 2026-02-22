using CleanArchitecture.Domain.AggregateModels.BasketModels;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IBasketRepository
    {
        Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken cancellationToken = default);
        Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket, CancellationToken cancellationToken = default);
        Task<bool> DeleteBasketAsync(string basketId, CancellationToken cancellationToken = default);
        
        IEnumerable<string> GetUsers();
    }
}
