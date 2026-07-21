using ECommerceApi.Models;

namespace ECommerceApi.Dtos.User
{
    public class UpdateUserDto
    {
        public string Email { get; set; } = "";
        public string Name { get; set; } = "";
        public string? Password { get; set; }
        public UserRole Role { get; set; }
    }
}
