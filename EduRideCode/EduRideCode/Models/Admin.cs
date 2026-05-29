namespace EduRideCode.Models
{
    public class Admin
    {

        public int AdminId { get; set; }

        // FK
        public int UserId { get; set; }

        public string Name { get; set; }

        public string Designation { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public User User { get; set; }

        public Admin()
        {
            CreatedAt = DateTime.Now;
        }
    }
}