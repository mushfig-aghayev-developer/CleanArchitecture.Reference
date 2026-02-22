using Microsoft.Extensions.Logging;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.AggregateModels.BasketModels;
using StackExchange.Redis;
using System.Text.Json;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly ILogger<BasketRepository> _logger;
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _database;
        private readonly JsonSerializerOptions _jsonOptions;

        public BasketRepository(ILogger<BasketRepository> logger, IConnectionMultiplexer redis)
        {
            _logger = logger;
            _redis = redis;
            _database = redis.GetDatabase();
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Getting basket: {BasketId}", basketId);
            
            var data = await _database.StringGetAsync(basketId);
            
            if (data.IsNullOrEmpty)
            {
                _logger.LogInformation("Basket not found: {BasketId}", basketId);
                return null;
            }

            _logger.LogInformation("Basket retrieved successfully: {BasketId}", basketId);
            return JsonSerializer.Deserialize<CustomerBasket>(data!, _jsonOptions);
        }

        public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Updating basket: {BasketId}", basket.Id);
            
            var json = JsonSerializer.Serialize(basket, _jsonOptions);
            var created = await _database.StringSetAsync(basket.Id, json, TimeSpan.FromDays(30));
            
            if (!created)
            {
                _logger.LogWarning("Problem occurred persisting the basket: {BasketId}", basket.Id);
                return null;
            }

            _logger.LogInformation("Basket item persisted successfully: {BasketId}", basket.Id);
            return await GetBasketAsync(basket.Id, cancellationToken);
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting basket: {BasketId}", basketId);
            
            var result = await _database.KeyDeleteAsync(basketId);
            
            if (result)
            {
                _logger.LogInformation("Basket deleted successfully: {BasketId}", basketId);
            }
            else
            {
                _logger.LogWarning("Failed to delete basket or basket not found: {BasketId}", basketId);
            }
            
            return result;
        }

        public IEnumerable<string> GetUsers()
        {
            var server = GetServer();
            var data = server.Keys();
            return data?.Select(k => k.ToString()) ?? Enumerable.Empty<string>();
        }

        private IServer GetServer()
        {
            var endpoints = _redis.GetEndPoints();
            return _redis.GetServer(endpoints.First());
        }
    }
}
