// Services/MembershipService.cs
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Data;
using OnlineLibrarySystem.DTOs;

namespace OnlineLibrarySystem.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly LibraryDbContext _context;
        private readonly INotificationService _notificationService;

        public MembershipService(LibraryDbContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<IEnumerable<MembershipDto>> GetAllPlans()
        {
            return await _context.Memberships
                .Where(m => m.IsActive)
                .Select(m => new MembershipDto
                {
                    MembershipId = m.MembershipId,
                    PlanName = m.PlanName,
                    MonthlyPrice = m.MonthlyPrice,
                    YearlyPrice = m.YearlyPrice,
                    MaxDownloadsPerMonth = m.MaxDownloadsPerMonth,
                    UnlimitedAccess = m.UnlimitedAccess,
                    Benefits = m.Benefits
                })
                .ToListAsync();
        }

        public async Task<bool> Subscribe(int customerId, int membershipId, string duration)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            var membership = await _context.Memberships.FindAsync(membershipId);

            if (customer == null || membership == null)
            {
                return false;
            }

            customer.MembershipId = membershipId;
            customer.MembershipType = membership.PlanName;
            customer.MembershipExpiry = duration.ToLower() == "yearly"
                ? DateTime.UtcNow.AddYears(1)
                : DateTime.UtcNow.AddMonths(1);

            await _context.SaveChangesAsync();

            await _notificationService.SendNotification(
                customerId,
                "Membership Activated",
                $"Your {membership.PlanName} membership has been activated.",
                "Membership"
            );

            return true;
        }

        public async Task<bool> CancelSubscription(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);

            if (customer == null || customer.MembershipId == null)
            {
                return false;
            }

            customer.MembershipId = null;
            customer.MembershipType = "Free";
            customer.MembershipExpiry = null;

            await _context.SaveChangesAsync();

            await _notificationService.SendNotification(
                customerId,
                "Membership Cancelled",
                "Your membership has been cancelled.",
                "Membership"
            );

            return true;
        }

        public async Task<bool> RenewSubscription(int customerId)
        {
            var customer = await _context.Customers
                .Include(c => c.Membership)
                .FirstOrDefaultAsync(c => c.UserId == customerId);

            if (customer == null || customer.Membership == null)
            {
                return false;
            }

            customer.MembershipExpiry = customer.MembershipExpiry.HasValue
                ? customer.MembershipExpiry.Value.AddMonths(1)
                : DateTime.UtcNow.AddMonths(1);

            await _context.SaveChangesAsync();

            await _notificationService.SendNotification(
                customerId,
                "Membership Renewed",
                $"Your {customer.Membership.PlanName} membership has been renewed.",
                "Membership"
            );

            return true;
        }
    }
}
