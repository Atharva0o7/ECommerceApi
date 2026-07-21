using ECommerceApi.Models;

namespace ECommerceApi.Dtos.User
{
    public class ProfileUserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public UserRole Role { get; set; }
    }
}
