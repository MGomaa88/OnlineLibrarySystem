// Services/IShoppingCartService.cs
using OnlineLibrarySystem.DTOs;

namespace OnlineLibrarySystem.Services
{
    public interface IShoppingCartService
    {
        Task<ShoppingCartDto> GetCart(int customerId);
        Task<bool> AddToCart(int customerId, int bookId);
        Task<bool> RemoveFromCart(int customerId, int bookId);
        Task<bool> ClearCart(int customerId);
        Task<decimal> GetCartTotal(int customerId);
    }
}
