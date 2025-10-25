using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineLibrarySystem.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Message { get; set; }

        public DateTime NotificationDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string NotificationType { get; set; }

        public bool IsRead { get; set; } = false;
    }
}