// Controllers/BooksController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLibrarySystem.DTOs;
using OnlineLibrarySystem.Services;

namespace OnlineLibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IConfiguration _configuration;

        public BooksController(IBookService bookService, IConfiguration configuration)
        {
            _bookService = bookService;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _bookService.GetAllBooks();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            try
            {
                var book = await _bookService.GetBookById(id);
                return Ok(book);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchBooks([FromQuery] string query)
        {
            var books = await _bookService.SearchBooks(query);
            return Ok(books);
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetBooksByCategory(string category)
        {
            var books = await _bookService.GetBooksByCategory(category);
            return Ok(books);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddBook([FromForm] AddBookRequest request)
        {
            try
            {
                if (request.PdfFile == null || request.CoverImage == null)
                {
                    return BadRequest(new { message = "PDF and cover image are required" });
                }

                // Save PDF file
                var pdfPath = await SaveFile(request.PdfFile, "pdfs");

                // Save cover image
                var coverPath = await SaveFile(request.CoverImage, "covers");

                var bookDto = new CreateBookDto
                {
                    Title = request.Title,
                    Author = request.Author,
                    ISBN = request.ISBN,
                    Category = request.Category,
                    Price = request.Price,
                    Description = request.Description,
                    Publisher = request.Publisher,
                    PublishDate = request.PublishDate,
                    FileSize = request.PdfFile.Length / (1024.0 * 1024.0) // Convert to MB
                };

                var book = await _bookService.AddBook(bookDto, pdfPath, coverPath);
                return CreatedAtAction(nameof(GetBook), new { id = book.BookId }, book);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveBook(int id)
        {
            var result = await _bookService.RemoveBook(id);
            if (result)
                return Ok(new { message = "Book removed successfully" });
            return NotFound(new { message = "Book not found" });
        }

        private async Task<string> SaveFile(IFormFile file, string folder)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "books", folder);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/books/{folder}/{uniqueFileName}";
        }
    }

    // Request model for file upload
    public class AddBookRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? Publisher { get; set; }
        public DateTime? PublishDate { get; set; }
        public IFormFile PdfFile { get; set; } = null!;
        public IFormFile CoverImage { get; set; } = null!;
    }
}