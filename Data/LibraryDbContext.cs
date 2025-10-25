// Data/LibraryDbContext.cs
using Microsoft.EntityFrameworkCore;
using OnlineLibrarySystem.Models;

namespace OnlineLibrarySystem.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure TPH (Table Per Hierarchy) for User inheritance
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<Admin>("Admin")
                .HasValue<Customer>("Customer");

            // Customer - ShoppingCart (One-to-One)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.ShoppingCart)
                .WithOne(sc => sc.Customer)
                .HasForeignKey<ShoppingCart>(sc => sc.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Customer - Membership (Many-to-One)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Membership)
                .WithMany(m => m.Customers)
                .HasForeignKey(c => c.MembershipId)
                .OnDelete(DeleteBehavior.SetNull);

            // Customer - Books (Many-to-Many for purchased books)
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.PurchasedBooks)
                .WithMany(b => b.Customers)
                .UsingEntity(j => j.ToTable("CustomerBooks"));

            // ShoppingCart - ShoppingCartItem
            modelBuilder.Entity<ShoppingCartItem>()
                .HasOne(sci => sci.ShoppingCart)
                .WithMany(sc => sc.Items)
                .HasForeignKey(sci => sci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShoppingCartItem>()
                .HasOne(sci => sci.Book)
                .WithMany(b => b.ShoppingCartItems)
                .HasForeignKey(sci => sci.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order - OrderItem
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Book)
                .WithMany(b => b.OrderItems)
                .HasForeignKey(oi => oi.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order - Payment (One-to-One)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Review - Customer
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Review - Book
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.ISBN)
                .IsUnique();

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Title);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Category);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Memberships
            modelBuilder.Entity<Membership>().HasData(
                new Membership
                {
                    MembershipId = 1,
                    PlanName = "Basic",
                    MonthlyPrice = 9.99m,
                    YearlyPrice = 99.99m,
                    MaxDownloadsPerMonth = 10,
                    UnlimitedAccess = false,
                    Benefits = "10 downloads per month, Basic support",
                    ValidityPeriod = 30
                },
                new Membership
                {
                    MembershipId = 2,
                    PlanName = "Premium",
                    MonthlyPrice = 19.99m,
                    YearlyPrice = 199.99m,
                    MaxDownloadsPerMonth = 50,
                    UnlimitedAccess = false,
                    Benefits = "50 downloads per month, Priority support, 20% discount on purchases",
                    ValidityPeriod = 30
                },
                new Membership
                {
                    MembershipId = 3,
                    PlanName = "Unlimited",
                    MonthlyPrice = 29.99m,
                    YearlyPrice = 299.99m,
                    MaxDownloadsPerMonth = 999999,
                    UnlimitedAccess = true,
                    Benefits = "Unlimited downloads, 24/7 support, 30% discount on purchases, Early access to new books",
                    ValidityPeriod = 30
                }
            );
        }
    }
}

// appsettings.json
/*
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OnlineLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyHere_MinimumLength32Characters!",
    "Issuer": "OnlineLibrarySystem",
    "Audience": "OnlineLibraryUsers",
    "ExpiryInHours": 24
  },
  "FileStorage": {
    "PdfPath": "wwwroot/books/pdfs",
    "CoverImagePath": "wwwroot/books/covers",
    "MaxFileSize": 52428800
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
*/
