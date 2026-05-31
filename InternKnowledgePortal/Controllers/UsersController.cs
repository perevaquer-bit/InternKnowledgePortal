using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Requests;
using Shared.DTOs.Responses;
using InternKnowledgePortal.Services;
using InternKnowledgePortal.Entities.Enums;

namespace InternKnowledgePortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly Data.AppDbContext _db;

        public UsersController(Data.AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll()
        {
            var users = await _db.Users
                .OrderBy(u => u.CreatedAt)
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Alias = u.Alias,
                    Email = u.Email,
                    Role = u.Role.ToString(),
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateUserRoleRequest request)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (!Enum.TryParse<UserRoleEnum>(request.Role, true, out var newRole))
                return BadRequest(new { message = "Invalid role. Valid roles: Admin, Contributor, Reader." });

            user.Role = newRole;
            await _db.SaveChangesAsync();

            return Ok(new UserResponse
            {
                Id = user.Id,
                Alias = user.Alias,
                Email = user.Email,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt
            });
        }
    }
}
