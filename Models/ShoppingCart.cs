using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OnlineLibrarySystem.Models
{
    public class ShoppingCart
    {
        [Key]
        public int CartId { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<ShoppingCartItem> Items { get; set; } = new HashSet<ShoppingCartItem>();
    }

    public class ShoppingCartItem
    {
        [Key]
        public int ItemId { get; set; }

        public int CartId { get; set; }
        public ShoppingCart ShoppingCart { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
    }
}