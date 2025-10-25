// DTOs/ShoppingCartDto.cs
using System.Collections.Generic;

namespace OnlineLibrarySystem.DTOs
{
    public class ShoppingCartDto
    {
        public int CartId { get; set; }
        public int CustomerId { get; set; }
        public List<BookDto> Books { get; set; }
        public decimal TotalAmount { get; set; }
    }
}