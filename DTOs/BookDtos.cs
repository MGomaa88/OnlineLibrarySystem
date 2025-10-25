// DTOs/BookDtos.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineLibrarySystem.DTOs
{
    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Publisher { get; set; }
        public DateTime? PublishDate { get; set; }
        public string CoverImagePath { get; set; }
        public double FileSize { get; set; }
        public double Rating { get; set; }
    }

    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public string ISBN { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        public string Description { get; set; }
        public string Publisher { get; set; }
        public DateTime? PublishDate { get; set; }
        public double FileSize { get; set; }
    }
}