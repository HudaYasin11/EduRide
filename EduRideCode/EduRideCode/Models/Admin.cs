namespace EduRideCode.Models
{
    public class Admin
    {
        public int AdminId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public Admin()
        {
            Role = "Admin";
            CreatedAt = DateTime.Now;
        }

        public Admin(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
            Role = "Admin";
            CreatedAt = DateTime.Now;
        }
    }
}
