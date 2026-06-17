using ClientContractManager.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ClientContractManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public IActionResult Login(LoginDto loginDto)
        {
            // Simple demo login for the prototype
            if (loginDto.Username != "admin" || loginDto.Password != "password123")
            {
                return Unauthorized(new
                {
                    Message = "Invalid username or password."
                });
            }

            var token = GenerateJwtToken(loginDto.Username);

            return Ok(new
            {
                Username = loginDto.Username,
                Token = token,
                Message = "Login successful. Use this token to access protected API endpoints."
            });
        }

        private string GenerateJwtToken(string username)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            string key = jwtSettings["Key"]!;
            string issuer = jwtSettings["Issuer"]!;
            string audience = jwtSettings["Audience"]!;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}