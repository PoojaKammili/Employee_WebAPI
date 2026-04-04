using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Employee_Management_API.Models;

namespace Employee_Management_API.Security
{
    public class JwtTokenGenerator
    {
        private readonly IConfiguration _configuration;
        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string TokenValidation(User user)
        {
            var jwtsetting = _configuration.GetRequiredSection("Jwt");
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtsetting["Key"]));
            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                (
                issuer: jwtsetting["Issuer"],
                audience: jwtsetting["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtsetting["DurationInMinutes"])),
                signingCredentials: credentials
                );
           
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
