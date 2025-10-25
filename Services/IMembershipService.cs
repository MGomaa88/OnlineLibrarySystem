// Services/IMembershipService.cs
using OnlineLibrarySystem.DTOs;

namespace OnlineLibrarySystem.Services
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipDto>> GetAllPlans();
        Task<bool> Subscribe(int customerId, int membershipId, string duration);
        Task<bool> CancelSubscription(int customerId);
        Task<bool> RenewSubscription(int customerId);
    }
}
