// Services/OrderService.cs
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
using OnlineLibrarySystem.DTOs;
using OnlineLibrarySystem.Models;

namespace OnlineLibrarySystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly LibraryDbContext _context;
        private readonly INotificationService _notificationService;

        public OrderService(LibraryDbContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<OrderDto> CreateOrder(int customerId)
        {
            var cart = await _context.ShoppingCarts
                .Include(sc => sc.Items)
                .ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(sc => sc.CustomerId == customerId);

            if (cart == null || !cart.Items.Any())
            {
                throw new Exception("Shopping cart is empty");
            }

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                OrderStatus = "Pending",
                OrderType = "Purchase"
            };

            decimal totalAmount = 0;

            foreach (var item in cart.Items)
            {
                var orderItem = new OrderItem
                {
                    BookId = item.BookId,
                    Price = item.Book.Price
                };
                order.OrderItems.Add(orderItem);
                totalAmount += item.Book.Price;
            }

            order.TotalAmount = totalAmount;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return MapToDto(order);
        }

        public async Task<OrderDto> ProcessPayment(int orderId, PaymentDto paymentDto)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                throw new Exception("Order not found");
            }

            // Simulate payment processing
            bool paymentSuccess = await ProcessPaymentGateway(paymentDto);

            var payment = new Payment
            {
                OrderId = orderId,
                Amount = order.TotalAmount,
                PaymentDate = DateTime.UtcNow,
                PaymentMethod = paymentDto.PaymentMethod,
                TransactionId = Guid.NewGuid().ToString(),
                PaymentStatus = paymentSuccess ? "Completed" : "Failed",
                PaymentGateway = paymentDto.PaymentGateway
            };

            _context.Payments.Add(payment);

            if (paymentSuccess)
            {
                order.OrderStatus = "Completed";

                // Grant book ownership to customer
                var customer = await _context.Customers
                    .Include(c => c.PurchasedBooks)
                    .FirstOrDefaultAsync(c => c.UserId == order.CustomerId);

                foreach (var item in order.OrderItems)
                {
                    if (!customer.PurchasedBooks.Any(b => b.BookId == item.BookId))
                    {
                        customer.PurchasedBooks.Add(item.Book);
                    }
                }

                // Clear shopping cart
                var cart = await _context.ShoppingCarts
                    .Include(sc => sc.Items)
                    .FirstOrDefaultAsync(sc => sc.CustomerId == order.CustomerId);

                if (cart != null)
                {
                    _context.ShoppingCartItems.RemoveRange(cart.Items);
                }

                // Send notification
                await _notificationService.SendNotification(
                    order.CustomerId,
                    "Purchase Successful",
                    $"Your order #{order.OrderId} has been completed. You can now download your books.",
                    "Purchase"
                );
            }
            else
            {
                order.OrderStatus = "Cancelled";
            }

            await _context.SaveChangesAsync();

            return MapToDto(order);
        }

        public async Task<IEnumerable<OrderDto>> GetCustomerOrders(int customerId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .Include(o => o.Payment)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => MapToDto(o))
                .ToListAsync();
        }

        public async Task<OrderDto> GetOrderById(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                throw new Exception("Order not found");

            return MapToDto(order);
        }

        private async Task<bool> ProcessPaymentGateway(PaymentDto paymentDto)
        {
            // Simulate payment gateway processing
            await Task.Delay(1000);
            // In real implementation, integrate with Stripe, PayPal, etc.
            return true; // Simulate successful payment
        }

        private OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                OrderType = order.OrderType,
                Books = order.OrderItems?.Select(oi => new BookDto
                {
                    BookId = oi.Book.BookId,
                    Title = oi.Book.Title,
                    Author = oi.Book.Author,
                    Price = oi.Price
                }).ToList()
            };
        }
    }
}
