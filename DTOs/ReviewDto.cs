// DTOs/ReviewDto.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineLibrarySystem.DTOs
{
    public class ReviewDto
    {
        public int ReviewId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int BookId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool IsVerifiedPurchase { get; set; }
    }

    public class CreateReviewDto
    {
        public int BookId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string Comment { get; set; }
    }
}
