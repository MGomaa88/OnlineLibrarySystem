// DTOs/MembershipDto.cs
namespace OnlineLibrarySystem.DTOs
{
    public class MembershipDto
    {
        public int MembershipId { get; set; }
        public string PlanName { get; set; }
        public decimal MonthlyPrice { get; set; }
        public decimal YearlyPrice { get; set; }
        public int MaxDownloadsPerMonth { get; set; }
        public bool UnlimitedAccess { get; set; }
        public string Benefits { get; set; }
    }

    public class SubscribeDto
    {
        public int MembershipId { get; set; }
        public string Duration { get; set; } // "monthly" or "yearly"
    }
}