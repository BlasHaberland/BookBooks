using BookBooks.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BookBooks.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            // Aquí implementas toda la lógica del JWT
            // 1. Obtener secret, issuer, audience
            var secret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? _configuration["Jwt:Secret"];
            var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? _configuration["Jwt:Issuer"];
            var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? _configuration["Jwt:Audience"];
            var expirationHours = Environment.GetEnvironmentVariable("JWT_EXPIRATION_HOURS") ?? _configuration["Jwt:ExpirationHours"];

            // 2. Crear key, claims, token

            if (string.IsNullOrEmpty(secret))
            {
                throw new InvalidOperationException("JWT Secret no está configurado");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("userId", user.Id.ToString()),
                new Claim("username", user.Username)
            };

            var expiration = DateTime.UtcNow.AddHours(int.Parse(expirationHours ?? "24"));

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            // 3. Devolver el string del token
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}