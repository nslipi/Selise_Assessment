using TaskManagement.API.Domain.Enums;

namespace TaskManagement.API.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public string Password { get; set; } 
    }
}
