using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Novitsky.Data;
using Novitsky.Models;
using Novitsky.Models.Auth;
using Novitsky.Services;

namespace Novitsky.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtTokenService _tokenService;

        public AuthController(AppDbContext context, IJwtTokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var existingUser = await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (existingUser != null)
                {
                    return BadRequest(new { message = "Пользователь с таким email уже существует" });
                }

                var user = new AppUser
                {
                    Name = request.Name,
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    Address = request.Address,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();

                var token = _tokenService.GenerateToken(user);

                var response = new AuthResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Token = token,
                    Expiration = DateTime.UtcNow.AddMinutes(60).Ticks
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при регистрации", error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

                if (user == null)
                {
                    return Unauthorized(new { message = "Неверный email или пароль" });
                }

                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return Unauthorized(new { message = "Неверный email или пароль" });
                }

                var token = _tokenService.GenerateToken(user);

                var response = new AuthResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Token = token,
                    Expiration = DateTime.UtcNow.AddMinutes(60).Ticks
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Ошибка при входе", error = ex.Message });
            }
        }
    }
}