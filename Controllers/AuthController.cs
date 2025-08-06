using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureApi.Data;
using SecureApi.DTOs;
using SecureApi.Models;
using SecureApi.Services;

namespace SecureApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly ApplicationDbContext _context;

        public AuthController(AuthService authService, ApplicationDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto request)
        {
            // Buscar el Role en la BD por su nombre
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == request.Role);
            if (role == null)
            {
                return BadRequest(new { message = "Rol inválido." });
            }

            var user = new User
            {
                Username = request.Username,
                RoleId = role.Id  // Asignar el Id del rol, no el objeto o string
            };

            var result = await _authService.Register(user, request.Password);

            if (!result)
                return BadRequest(new { message = "El usuario ya existe." });

            return Ok(new { message = "Usuario registrado correctamente." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto request)
        {
            var user = await _authService.Login(request.Username, request.Password);

            if (user == null)
                return Unauthorized("Usuario o contraseña incorrectos.");

            var token = _authService.GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user.Id,
                user.Username,
                Role = user.Role?.Name
            });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _authService.GetAllUsers();
            return Ok(users);
        }
    }
}
