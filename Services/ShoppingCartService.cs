
// Services/ShoppingCartService.cs
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
using OnlineLibrarySystem.DTOs;
using OnlineLibrarySystem.Models;

namespace OnlineLibrarySystem.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly LibraryDbContext _context;

        public ShoppingCartService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<ShoppingCartDto> GetCart(int customerId)
        {
            var cart = await _context.ShoppingCarts
                .Include(sc => sc.Items)
                .ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(sc => sc.CustomerId == customerId);

            if (cart == null)
            {
                throw new Exception("Cart not found");
            }

            return new ShoppingCartDto
            {
                CartId = cart.CartId,
                CustomerId = cart.CustomerId,
                Books = cart.Items.Select(i => new BookDto
                {
                    BookId = i.Book.BookId,
                    Title = i.Book.Title,
                    Author = i.Book.Author,
                    Price = i.Book.Price,
                    CoverImagePath = i.Book.CoverImagePath
                }).ToList(),
                TotalAmount = cart.Items.Sum(i => i.Book.Price)
            };
        }

        public async Task<bool> AddToCart(int customerId, int bookId)
        {
            var cart = await _context.ShoppingCarts
                .Include(sc => sc.Items)
                .FirstOrDefaultAsync(sc => sc.CustomerId == customerId);

            if (cart == null)
            {
                throw new Exception("Cart not found");
            }

            // Check if book already in cart
            if (cart.Items.Any(i => i.BookId == bookId))
            {
                throw new Exception("Book already in cart");
            }

            // Check if customer already owns the book
            var customer = await _context.Customers
                .Include(c => c.PurchasedBooks)
                .FirstOrDefaultAsync(c => c.UserId == customerId);

            if (customer.PurchasedBooks.Any(b => b.BookId == bookId))
            {
                throw new Exception("You already own this book");
            }

            var cartItem = new ShoppingCartItem
            {
                CartId = cart.CartId,
                BookId = bookId,
                AddedDate = DateTime.UtcNow
            };

            _context.ShoppingCartItems.Add(cartItem);
            cart.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveFromCart(int customerId, int bookId)
        {
            var cart = await _context.ShoppingCarts
                .Include(sc => sc.Items)
                .FirstOrDefaultAsync(sc => sc.CustomerId == customerId);

            if (cart == null)
            {
                return false;
            }

            var item = cart.Items.FirstOrDefault(i => i.BookId == bookId);
            if (item == null)
            {
                return false;
            }

            _context.ShoppingCartItems.Remove(item);
            cart.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ClearCart(int customerId)
        {
            var cart = await _context.ShoppingCarts
                .Include(sc => sc.Items)
                .FirstOrDefaultAsync(sc => sc.CustomerId == customerId);

            if (cart == null)
            {
                return false;
            }

            _context.ShoppingCartItems.RemoveRange(cart.Items);
            cart.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<decimal> GetCartTotal(int customerId)
        {
            var cart = await _context.ShoppingCarts
                .Include(sc => sc.Items)
                .ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(sc => sc.CustomerId == customerId);

            return cart?.Items.Sum(i => i.Book.Price) ?? 0;
        }
    }
}
