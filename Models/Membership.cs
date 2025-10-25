using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLibrarySystem.Models
{
    public class Membership
    {
        [Key]
        public int MembershipId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PlanName { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal MonthlyPrice { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal YearlyPrice { get; set; }

        public int MaxDownloadsPerMonth { get; set; }

        public bool UnlimitedAccess { get; set; }

        [MaxLength(500)]
        public string Benefits { get; set; }

        public int ValidityPeriod { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Customer> Customers { get; set; }
    }
}