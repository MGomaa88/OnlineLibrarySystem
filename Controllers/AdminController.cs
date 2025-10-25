// Controllers/AdminController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
//using System.Web.Http;

namespace OnlineLibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public AdminController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet("reports/sales")]
        public async Task<IActionResult> GetSalesReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Orders
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.OrderDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.OrderDate <= endDate.Value);

            var orders = await query.ToListAsync();

            var report = new
            {
                TotalOrders = orders.Count,
                TotalRevenue = orders.Where(o => o.OrderStatus == "Completed").Sum(o => o.TotalAmount),
                CompletedOrders = orders.Count(o => o.OrderStatus == "Completed"),
                CancelledOrders = orders.Count(o => o.OrderStatus == "Cancelled"),
                TopSellingBooks = orders
                    .Where(o => o.OrderStatus == "Completed")
                    .SelectMany(o => o.OrderItems)
                    .GroupBy(oi => new { oi.Book.BookId, oi.Book.Title })
                    .Select(g => new
                    {
                        BookId = g.Key.BookId,
                        Title = g.Key.Title,
                        TotalSales = g.Count()
                    })
                    .OrderByDescending(x => x.TotalSales)
                    .Take(10)
                    .ToList()
            };

            return Ok(report);
        }

        [HttpGet("reports/customers")]
        public async Task<IActionResult> GetCustomerReport()
        {
            var totalCustomers = await _context.Customers.CountAsync();
            var activeMembers = await _context.Customers
                .Where(c => c.MembershipId != null && c.MembershipExpiry > DateTime.UtcNow)
                .CountAsync();

            var membershipDistribution = await _context.Customers
                .Where(c => c.MembershipId != null)
                .GroupBy(c => c.MembershipType)
                .Select(g => new
                {
                    MembershipType = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var report = new
            {
                TotalCustomers = totalCustomers,
                ActiveMembers = activeMembers,
                FreeUsers = totalCustomers - activeMembers,
                MembershipDistribution = membershipDistribution
            };

            return Ok(report);
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _context.Customers
                .Include(c => c.Membership)
                .Select(c => new
                {
                    c.UserId,
                    c.Name,
                    c.Email,
                    c.RegistrationDate,
                    c.MembershipType,
                    c.MembershipExpiry,
                    MembershipPlan = c.Membership != null ? c.Membership.PlanName : "Free"
                })
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("books/stats")]
        public async Task<IActionResult> GetBookStats()
        {
            var totalBooks = await _context.Books.CountAsync(b => b.IsActive);
            var totalCategories = await _context.Books
                .Where(b => b.IsActive)
                .Select(b => b.Category)
                .Distinct()
                .CountAsync();

            var categoryDistribution = await _context.Books
                .Where(b => b.IsActive)
                .GroupBy(b => b.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var report = new
            {
                TotalBooks = totalBooks,
                TotalCategories = totalCategories,
                CategoryDistribution = categoryDistribution
            };

            return Ok(report);
        }
    }
}