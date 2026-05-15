namespace EduRideCode.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } 
        public DateTime CreatedAt { get; set; }

        public User()
        {
            CreatedAt = DateTime.Now;
        }

        public User(string email, string password, string role)
        {
            Email = email;
            Password = password;
            Role = role;
            CreatedAt = DateTime.Now;
        }
    }
}
