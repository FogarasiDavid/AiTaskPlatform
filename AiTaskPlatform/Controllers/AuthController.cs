using AiTaskPlatform.Domain.Entities;
using AiTaskPlatform.Infrastructure.Persistence;
using AiTaskPlatform.Infrastructure.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiTaskPlatform.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenGenerator _tokenGenerator;

        public AuthController(ApplicationDbContext context, JwtTokenGenerator tokenGenerator)
        {
            _context = context;
            _tokenGenerator = tokenGenerator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Email.Value == request.Email))
            {
                return BadRequest("Az email cím már foglalt.");
            }

            var email = new Domain.ValueObjects.Email(request.Email);
            var user = new User(email);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { UserId = user.Id });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.Value == request.Email);

            if (user == null)
                return Unauthorized("Hibás email vagy jelszó."); 

            var token = _tokenGenerator.GenerateToken(user);

            return Ok(new { Token = token });
        }
    }

    public record RegisterRequest(string Email, string Password);
    public record LoginRequest(string Email, string Password);
}