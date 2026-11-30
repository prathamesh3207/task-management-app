using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Task_API.Data;
using Task_API.DTO;
using Task_API.Models;

namespace Task_API.Services
{
    public class JwtService 
    {

        private readonly IConfiguration configuration;
        private readonly TaskDbContext appDBContext;

        public JwtService(IConfiguration configuration, TaskDbContext appDBContext)
        {
            this.configuration = configuration;
            this.appDBContext = appDBContext;
        }
        public async Task<string> CreateToken(Users user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Roles),
                new Claim(ClaimTypes.NameIdentifier, user.Username.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15), // Use UtcNow to prevent local time validation failures
                signingCredentials: creds
            );
            var tokenHandler = new JwtSecurityTokenHandler().WriteToken(token);
          
            return tokenHandler;
        }
    }
}
