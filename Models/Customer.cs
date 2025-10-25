using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OnlineLibrarySystem.Models
{
    public class Customer : User
    {
        public Customer()
        {
            Role = "Customer";
            PurchasedBooks = new HashSet<Book>();
            Orders = new HashSet<Order>();
            Reviews = new HashSet<Review>();
        }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string MembershipType { get; set; } = "Free";

        public DateTime? MembershipExpiry { get; set; }

        public int? MembershipId { get; set; }
        public Membership Membership { get; set; }

        public ShoppingCart ShoppingCart { get; set; }

        public ICollection<Book> PurchasedBooks { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}