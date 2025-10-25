// Controllers/ReviewsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
using OnlineLibrarySystem.DTOs;
using OnlineLibrarySystem.Models;
using System.Security.Claims;

namespace OnlineLibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public ReviewsController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetBookReviews(int bookId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.Customer)
                .Where(r => r.BookId == bookId)
                .OrderByDescending(r => r.ReviewDate)
                .Select(r => new ReviewDto
                {
                    ReviewId = r.ReviewId,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer.Name,
                    BookId = r.BookId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    ReviewDate = r.ReviewDate,
                    IsVerifiedPurchase = r.IsVerifiedPurchase
                })
                .ToListAsync();

            return Ok(reviews);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto reviewDto)
        {
            try
            {
                var customerId = GetCurrentUserId();

                // Check if customer owns the book
                var customer = await _context.Customers
                    .Include(c => c.PurchasedBooks)
                    .FirstOrDefaultAsync(c => c.UserId == customerId);

                var ownsBook = customer.PurchasedBooks.Any(b => b.BookId == reviewDto.BookId);

                // Check if already reviewed
                var existingReview = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.CustomerId == customerId && r.BookId == reviewDto.BookId);

                if (existingReview != null)
                    return BadRequest(new { message = "You have already reviewed this book" });

                var review = new Review
                {
                    CustomerId = customerId,
                    BookId = reviewDto.BookId,
                    Rating = reviewDto.Rating,
                    Comment = reviewDto.Comment,
                    ReviewDate = DateTime.UtcNow,
                    IsVerifiedPurchase = ownsBook
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                // Update book rating
                await UpdateBookRating(reviewDto.BookId);

                return Ok(new { message = "Review added successfully", reviewId = review.ReviewId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Customer")]
        [HttpPut("{reviewId}")]
        public async Task<IActionResult> UpdateReview(int reviewId, [FromBody] CreateReviewDto reviewDto)
        {
            try
            {
                var customerId = GetCurrentUserId();
                var review = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.CustomerId == customerId);

                if (review == null)
                    return NotFound(new { message = "Review not found" });

                review.Rating = reviewDto.Rating;
                review.Comment = reviewDto.Comment;

                await _context.SaveChangesAsync();
                await UpdateBookRating(review.BookId);

                return Ok(new { message = "Review updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Customer")]
        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var customerId = GetCurrentUserId();
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.CustomerId == customerId);

            if (review == null)
                return NotFound(new { message = "Review not found" });

            var bookId = review.BookId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            await UpdateBookRating(bookId);

            return Ok(new { message = "Review deleted successfully" });
        }

        private async Task UpdateBookRating(int bookId)
        {
            var book = await _context.Books
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book != null)
            {
                book.Rating = book.Reviews.Any() ? book.Reviews.Average(r => r.Rating) : 0;
                await _context.SaveChangesAsync();
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim);
        }
    }
}
