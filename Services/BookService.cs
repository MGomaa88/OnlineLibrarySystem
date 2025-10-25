// Services/BookService.cs
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
using OnlineLibrarySystem.DTOs;
using OnlineLibrarySystem.Models;

namespace OnlineLibrarySystem.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooks()
        {
            var books = await _context.Books
                .Where(b => b.IsActive)
                .ToListAsync();

            return books.Select(b => MapToDto(b));
        }

        public async Task<BookDto> GetBookById(int bookId)
        {
            var book = await _context.Books
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(b => b.BookId == bookId && b.IsActive);

            if (book == null)
                throw new Exception("Book not found");

            return MapToDto(book);
        }

        public async Task<IEnumerable<BookDto>> SearchBooks(string searchTerm)
        {
            var books = await _context.Books
                .Where(b => b.IsActive &&
                    (b.Title.Contains(searchTerm) ||
                     b.Author.Contains(searchTerm) ||
                     b.Category.Contains(searchTerm)))
                .ToListAsync();

            return books.Select(b => MapToDto(b));
        }

        public async Task<BookDto> AddBook(CreateBookDto bookDto, string pdfPath, string coverPath)
        {
            if (await _context.Books.AnyAsync(b => b.ISBN == bookDto.ISBN))
            {
                throw new Exception("Book with this ISBN already exists");
            }

            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                ISBN = bookDto.ISBN,
                Category = bookDto.Category,
                Price = bookDto.Price,
                Description = bookDto.Description,
                Publisher = bookDto.Publisher,
                PublishDate = bookDto.PublishDate,
                PdfFilePath = pdfPath,
                CoverImagePath = coverPath,
                FileSize = bookDto.FileSize,
                IsActive = true
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return MapToDto(book);
        }

        public async Task<bool> RemoveBook(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return false;

            book.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<BookDto>> GetBooksByCategory(string category)
        {
            var books = await _context.Books
                .Where(b => b.IsActive && b.Category == category)
                .ToListAsync();

            return books.Select(b => MapToDto(b));
        }

        public async Task<double> GetAverageRating(int bookId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.BookId == bookId)
                .ToListAsync();

            return reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        }

        // Made static to fix EF Core warning
        private static BookDto MapToDto(Book book)
        {
            return new BookDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                Category = book.Category,
                Price = book.Price,
                Description = book.Description,
                Publisher = book.Publisher,
                PublishDate = book.PublishDate,
                CoverImagePath = book.CoverImagePath,
                FileSize = book.FileSize,
                Rating = book.Rating
            };
        }
    }
}