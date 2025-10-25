
// Services/IOrderService.cs
using OnlineLibrarySystem.DTOs;

namespace OnlineLibrarySystem.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrder(int customerId);
        Task<OrderDto> ProcessPayment(int orderId, PaymentDto paymentDto);
        Task<IEnumerable<OrderDto>> GetCustomerOrders(int customerId);
        Task<OrderDto> GetOrderById(int orderId);
    }
}

