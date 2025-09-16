using CartService.Models;
using CartService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly CartRepository _cartRepository;
        public CartController(CartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(int userId)
        {
            var items = await _cartRepository.GetCartItemsAsync(userId);
            return Ok(items);
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> AddOrUpdateCartItem(int userId, [FromBody] CartItemDto dto)
        {
            var item = new CartItem
            {
                CartItemId = Guid.NewGuid().ToString(),
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                ExpiryTime = DateTime.UtcNow.AddHours(24)
            };
            await _cartRepository.AddOrUpdateCartItemAsync(userId, item, TimeSpan.FromHours(24));
            return Ok(item);
        }

        [HttpDelete("{userId}/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int userId, string cartItemId)
        {
            await _cartRepository.RemoveCartItemAsync(userId, cartItemId);
            return NoContent();
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            await _cartRepository.ClearCartAsync(userId);
            return NoContent();
        }
    }
}
