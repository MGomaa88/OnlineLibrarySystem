using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace OnlineLibrarySystem.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        [MaxLength(100)]
        public string Author { get; set; }

        [MaxLength(20)]
        public string ISBN { get; set; }

        [MaxLength(50)]
        public string Category { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(100)]
        public string Publisher { get; set; }

        public DateTime? PublishDate { get; set; }

        [Required]
        public string PdfFilePath { get; set; }

        public string CoverImagePath { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public double FileSize { get; set; }

        [Column(TypeName = "decimal(3, 2)")]
        public double Rating { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Customer> Customers { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<ShoppingCartItem> ShoppingCartItems { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}