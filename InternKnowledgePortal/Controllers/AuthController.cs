using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Requests;
using Shared.DTOs.Responses;
using InternKnowledgePortal.Services;

namespace InternKnowledgePortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Data.AppDbContext _db;
        private readonly JwtService _jwt;

        public AuthController(Data.AppDbContext db, JwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            var token = _jwt.GenerateToken(user.Id, user.Email, user.Role.ToString());

            return Ok(new LoginResponse
            {
                Token = token,
                Alias = user.Alias,
                Email = user.Email,
                Role = user.Role.ToString()
            });
        }

        [HttpPost("register")]
        public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest request)
        {
            var emailExists = await _db.Users.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower());
            if (emailExists)
                return Conflict(new { message = "A user with this email already exists." });

            var aliasExists = await _db.Users.AnyAsync(u => u.Alias.ToLower() == request.Alias.ToLower());
            if (aliasExists)
                return Conflict(new { message = "This alias is already taken." });

            var user = new Entities.UserEntity
            {
                Id = Guid.NewGuid(),
                Alias = request.Alias,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = Entities.Enums.UserRoleEnum.Reader,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = _jwt.GenerateToken(user.Id, user.Email, user.Role.ToString());

            return Ok(new LoginResponse
            {
                Token = token,
                Alias = user.Alias,
                Email = user.Email,
                Role = user.Role.ToString()
            });
        }
    }
}
