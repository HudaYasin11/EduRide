namespace EduRideCode.Models
{
    public class User
    {
        private int UserId { get; set; }
        private string FirstName { get; set; }  
        private string LastName { get; set; }   
        private string email { get; set; }
        public string PhoneNo { get; set; }
        public string Role { get; set; } 
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }
}
