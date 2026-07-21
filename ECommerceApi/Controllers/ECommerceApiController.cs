using ECommerceApi.Data;
using ECommerceApi.Dtos.User;
using ECommerceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace ECommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ECommerceApiController : ControllerBase
    {
        private ApplicationDbContext _context;
        private PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        private readonly IConfiguration _configuration;

        public ECommerceApiController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        [HttpGet]
        public ActionResult Get()
        {
            var users = _context.Users;
            return Ok(users);
        }

        [HttpGet("{Id}")]
        public ActionResult GetById(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return BadRequest();
            return Ok(user);
        }

        [Authorize]
        [HttpGet("profile")]
        public ActionResult GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();
            var user = _context.Users.Find(int.Parse(userId));
            if (user == null) return NotFound();
            ProfileUserDto profileDto = new ProfileUserDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role
            };
            return Ok(profileDto);
        }
        
        [HttpPost]
        public ActionResult Register(RegisterUserDto userDto)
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
        public ActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return BadRequest();
            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id,UpdateUserDto user)
        {
            var _user = _context.Users.Find(id);
            if (_user == null) return NotFound();
            _user.Email = user.Email;
            _user.Name = user.Name;
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                _user.Password = _passwordHasher.HashPassword(_user, user.Password);
            }
            _user.Role = user.Role;
            _context.SaveChanges();
            return Ok(_user);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginUserDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email);

            if (user == null) return BadRequest("Email Not Found.");

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);

            if (result == PasswordVerificationResult.Failed) return BadRequest("WrongePassword");

            string token = GenerateJwtToken(user);

            return Ok(new { token });
        }

        
        
        
        
        
        




        //////////////////////////////JwtGenerator/////////////////////////////////////
        private string GenerateJwtToken(User user)
        {
            //var claims = new[]  //old working but not storing id
            //{
            //    new Claim(JwtRegisteredClaimNames.Sub,user.Email ?? ""),
            //    new Claim("Id",user.Id.ToString()),
            //    new Claim(JwtRegisteredClaimNames.Jti,System.Guid.NewGuid().ToString())
            //};
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Name),
                new Claim(ClaimTypes.Email,user.Email??""),
                new Claim(ClaimTypes.Role,user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };
            var keyString = _configuration["JwtConfig:Key"];
            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            if (string.IsNullOrEmpty(keyString) || string.IsNullOrEmpty(issuer))
            {
                throw new System.InvalidOperationException(
                    "Jwt configuration (JwtConfig:Key and JwtConfig:Issuer) is missing.");
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: System.DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        
        
        }

    }
}
