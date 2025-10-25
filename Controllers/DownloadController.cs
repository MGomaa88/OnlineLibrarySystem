// Controllers/DownloadController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
using System.Security.Claims;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace OnlineLibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class DownloadController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public DownloadController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet("library")]
        public async Task<IActionResult> GetMyLibrary()
        {
            var customerId = GetCurrentUserId();
            var customer = await _context.Customers
                .Include(c => c.PurchasedBooks)
                .FirstOrDefaultAsync(c => c.UserId == customerId);

            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            var books = customer.PurchasedBooks.Select(b => new
            {
                b.BookId,
                b.Title,
                b.Author,
                b.Category,
                b.CoverImagePath,
                b.FileSize,
                PurchaseDate = DateTime.UtcNow // You can track this in OrderItems if needed
            });

            return Ok(books);
        }

        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> DownloadBook(int bookId)
        {
            try
            {
                var customerId = GetCurrentUserId();
                var customer = await _context.Customers
                    .Include(c => c.PurchasedBooks)
                    .Include(c => c.Membership)
                    .FirstOrDefaultAsync(c => c.UserId == customerId);

                if (customer == null)
                    return NotFound(new { message = "Customer not found" });

                // Check ownership
                var book = customer.PurchasedBooks.FirstOrDefault(b => b.BookId == bookId);
                if (book == null)
                    return Unauthorized(new { message = "You don't own this book. Please purchase it first." });

                // Check membership download limits (optional)
                if (customer.Membership != null && !customer.Membership.UnlimitedAccess)
                {
                    // Implement download counting logic here if needed
                }

                // Get the PDF file path
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.PdfFilePath.TrimStart('/'));

                if (!System.IO.File.Exists(filePath))
                    return NotFound(new { message = "PDF file not found" });

                // Apply watermark
                var watermarkedPdf = ApplyWatermark(filePath, customer.Email);

                return File(watermarkedPdf, "application/pdf", $"{book.Title}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private byte[] ApplyWatermark(string pdfPath, string watermarkText)
        {
            using (var existingPdfStream = new FileStream(pdfPath, FileMode.Open, FileAccess.Read))
            using (var outputStream = new MemoryStream())
            {
                var reader = new PdfReader(existingPdfStream);
                var stamper = new PdfStamper(reader, outputStream);

                var font = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    var contentByte = stamper.GetOverContent(i);
                    contentByte.SaveState();

                    // Set transparency
                    PdfGState gState = new PdfGState();
                    gState.FillOpacity = 0.3f;
                    contentByte.SetGState(gState);

                    // Add watermark text
                    contentByte.BeginText();
                    contentByte.SetFontAndSize(font, 40);
                    contentByte.SetColorFill(BaseColor.GRAY);
                    contentByte.ShowTextAligned(Element.ALIGN_CENTER,
                        $"Licensed to: {watermarkText}",
                        reader.GetPageSize(i).Width / 2,
                        reader.GetPageSize(i).Height / 2,
                        45);
                    contentByte.EndText();
                    contentByte.RestoreState();
                }

                stamper.Close();
                reader.Close();

                return outputStream.ToArray();
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim);
        }
    }
}