using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace CleanArchitecture.Infrastructure.Extensions
{
    public static class RedisRegistration
    {
        public static IConnectionMultiplexer ConfigureRedis(this IServiceProvider services, IConfiguration configuration)
        {
            var connectionString = configuration["RedisSettings:ConnectionString"]
                ?? configuration.GetConnectionString("Redis");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Redis connection string not found. Please configure 'RedisSettings:ConnectionString' or 'ConnectionStrings:Redis' in appsettings.json");
            }

            var redisConf = ConfigurationOptions.Parse(connectionString, true);
            redisConf.ResolveDns = true;
            redisConf.AbortOnConnectFail = false;
            redisConf.ConnectTimeout = 5000;

            return ConnectionMultiplexer.Connect(redisConf);
        }

        public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var logger = sp.GetService<ILogger<IConnectionMultiplexer>>();
                
                try
                {
                    var redis = sp.ConfigureRedis(configuration);
                    logger?.LogInformation("Redis connection established successfully");
                    return redis;
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to connect to Redis");
                    throw;
                }
            });

            return services;
        }
    }
}
