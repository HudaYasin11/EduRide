using System;
using System.ComponentModel.DataAnnotations;

namespace EduRideCode.Models
{
    public class User
    {

        public int UserId { get; set; }
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
        public string Status { get; set; } = "Pending";  // Pending, Approved, Rejected
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public int? ApprovedByAdminId { get; set; }

        // Navigation
        public Admin ApprovedByAdmin { get; set; }

        public User()
        {
            CreatedAt = DateTime.Now;
        }
    }
}