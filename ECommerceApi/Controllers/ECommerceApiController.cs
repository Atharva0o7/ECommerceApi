using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ECommerceApi.Data;
using ECommerceApi.Dtos;
using ECommerceApi.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ECommerceApiController : ControllerBase
    {
        private ApplicationDbContext _context;
        private PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public ECommerceApiController (ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public ActionResult Register(UserDto userDto)
        {
            var existingUser = _context.Users.FirstOrDefault(x => x.Email == userDto.Email);
            if (existingUser != null) return BadRequest("email alredy Exists.");
            User newUser = new User();
            newUser.Email = userDto.Email;
            newUser.Name = userDto.Name;
            newUser.Password = _passwordHasher.HashPassword(newUser, userDto.Password);
             
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult deleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return BadRequest();
            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok();
        }


    }
}
