using System.ComponentModel.DataAnnotations;

namespace SmartDairy.DTO
{
    public class UserRegisterDTO
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }
}