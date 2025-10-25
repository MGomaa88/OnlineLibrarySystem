// Controllers/ShoppingCartController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLibrarySystem.Services;
using System.Security.Claims;

namespace OnlineLibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartService _cartService;

        public ShoppingCartController(IShoppingCartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                var customerId = GetCurrentUserId();
                var cart = await _cartService.GetCart(customerId);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("add/{bookId}")]
        public async Task<IActionResult> AddToCart(int bookId)
        {
            try
            {
                var customerId = GetCurrentUserId();
                await _cartService.AddToCart(customerId, bookId);
                return Ok(new { message = "Book added to cart" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("remove/{bookId}")]
        public async Task<IActionResult> RemoveFromCart(int bookId)
        {
            var customerId = GetCurrentUserId();
            var result = await _cartService.RemoveFromCart(customerId, bookId);
            if (result)
                return Ok(new { message = "Book removed from cart" });
            return NotFound(new { message = "Book not found in cart" });
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var customerId = GetCurrentUserId();
            await _cartService.ClearCart(customerId);
            return Ok(new { message = "Cart cleared" });
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim);
        }
    }
}