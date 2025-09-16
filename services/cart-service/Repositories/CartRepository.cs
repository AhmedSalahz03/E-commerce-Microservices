using CartService.Models;
using StackExchange.Redis;
using System.Text.Json;

namespace CartService.Repositories
{
    public class CartRepository
    {
        private readonly IDatabase _db;
        private const string CartPrefix = "cart:";

        public CartRepository(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task AddOrUpdateCartItemAsync(int userId, CartItem item, TimeSpan? ttl)
        {
            string key = CartPrefix + userId;
            string value = JsonSerializer.Serialize(item);
            await _db.HashSetAsync(key, item.CartItemId, value);
            if (ttl.HasValue)
                await _db.KeyExpireAsync(key, ttl);
        }

        public async Task<List<CartItem>> GetCartItemsAsync(int userId)
        {
            string key = CartPrefix + userId;
            var entries = await _db.HashGetAllAsync(key);
            return entries.Select(e => JsonSerializer.Deserialize<CartItem>(e.Value)).ToList();
        }

        public async Task RemoveCartItemAsync(int userId, string cartItemId)
        {
            string key = CartPrefix + userId;
            await _db.HashDeleteAsync(key, cartItemId);
        }

        public async Task ClearCartAsync(int userId)
        {
            string key = CartPrefix + userId;
            await _db.KeyDeleteAsync(key);
        }
    }
}
