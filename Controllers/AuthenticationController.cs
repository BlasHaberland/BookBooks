using BookBooks.Data;
using BookBooks.DTOs;
using BookBooks.Models;
using BookBooks.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookBooks.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // -> ej: /api/authentication
    public class AuthenticationController : ControllerBase
    {
        private readonly BookBooksContext _context;
        private readonly IConfiguration _configuration; // Para JWT settings
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IJwtService _jwtService;
        public AuthenticationController(BookBooksContext context, IConfiguration configuration, IJwtService jwtService)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
            _jwtService = jwtService;
        }

        // Aquí irán los métodos de login, register, etc.
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            // 1. Validar que username y password no estén vacíos
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "El nombre de usuario y la contraseña son obligatorios." });
            }
            // 2. Buscar el usuario por username en la base de datos (y que esté activo)
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);
            // 3. Verificar la contraseña usando _passwordHasher.VerifyHashedPassword()
            if (user == null)
            {
                return Unauthorized(new { Message = "Credenciales inválidas." });
            }
            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verificationResult != PasswordVerificationResult.Success)
            {
                return Unauthorized(new { Message = "Credenciales inválidas." });
            }

            // 4. Si es correcto, generar el token JWT
            var token = _jwtService.GenerateToken(user);

            // 5. Devolver LoginResponse con el token y datos del usuario
            var response = new LoginResponse
            {
                Token = token,
                User = new UserResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    DateJoined = user.DateJoined
                }
            };
            return Ok(response);
        }


    }

}