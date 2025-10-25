// DTOs/OrderDtos.cs
using System;
using System.Collections.Generic;

namespace OnlineLibrarySystem.DTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public string OrderType { get; set; }
        public List<BookDto> Books { get; set; }
    }

    public class PaymentDto
    {
        public string PaymentMethod { get; set; }
        public string PaymentGateway { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
    }
}
