// Services/IBookService.cs
using OnlineLibrarySystem.DTOs;

namespace OnlineLibrarySystem.Services
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooks();
        Task<BookDto> GetBookById(int bookId);
        Task<IEnumerable<BookDto>> SearchBooks(string searchTerm);
        Task<BookDto> AddBook(CreateBookDto bookDto, string pdfPath, string coverPath);
        Task<bool> RemoveBook(int bookId);
        Task<IEnumerable<BookDto>> GetBooksByCategory(string category);
        Task<double> GetAverageRating(int bookId);
    }
}