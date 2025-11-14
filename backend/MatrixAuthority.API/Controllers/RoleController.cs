using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MatrixAuthority.API.Controllers
{
    /// <summary>
    /// Role Management Controller
    /// Manages roles for BPM approval system (ROLE type approval)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RoleController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all roles
        /// GET /api/role
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isActive)
        {
            try
            {
                var query = _context.Roles.AsQueryable();

                if (isActive.HasValue)
                {
                    query = query.Where(r => r.IsActive == isActive.Value);
                }

                var roles = await query
                    .OrderBy(r => r.RoleName)
                    .ToListAsync();

                return Ok(new { success = true, data = roles, count = roles.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get role by ID
        /// GET /api/role/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var role = await _context.Roles
                    .Include(r => r.UserRoles)
                        .ThenInclude(ur => ur.User)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (role == null)
                {
                    return NotFound(new { success = false, message = "Role not found" });
                }

                return Ok(new { success = true, data = role });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create new role
        /// POST /api/role
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoleCreateDto dto)
        {
            try
            {
                // Validate role code uniqueness
                var exists = await _context.Roles
                    .AnyAsync(r => r.RoleCode == dto.RoleCode);

                if (exists)
                {
                    return BadRequest(new { success = false, message = "Role code already exists" });
                }

                var role = new Role
                {
                    RoleCode = dto.RoleCode,
                    RoleName = dto.RoleName,
                    Description = dto.Description,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Roles.Add(role);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = role,
                    message = "Role created successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Update role
        /// PUT /api/role/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RoleUpdateDto dto)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "Role not found" });
                }

                // Check if new role code is taken by another role
                if (dto.RoleCode != role.RoleCode)
                {
                    var exists = await _context.Roles
                        .AnyAsync(r => r.RoleCode == dto.RoleCode && r.Id != id);

                    if (exists)
                    {
                        return BadRequest(new { success = false, message = "Role code already exists" });
                    }
                }

                role.RoleCode = dto.RoleCode;
                role.RoleName = dto.RoleName;
                role.Description = dto.Description;
                role.IsActive = dto.IsActive;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = role,
                    message = "Role updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Delete role
        /// DELETE /api/role/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var role = await _context.Roles
                    .Include(r => r.UserRoles)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (role == null)
                {
                    return NotFound(new { success = false, message = "Role not found" });
                }

                // Check if role is in use
                if (role.UserRoles.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Cannot delete role that is assigned to users. Remove all user assignments first."
                    });
                }

                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Role deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Assign role to user
        /// POST /api/role/{roleId}/users/{userId}
        /// </summary>
        [HttpPost("{roleId}/users/{userId}")]
        public async Task<IActionResult> AssignToUser(int roleId, int userId)
        {
            try
            {
                // Validate role exists
                var role = await _context.Roles.FindAsync(roleId);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "Role not found" });
                }

                // Validate user exists
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "User not found" });
                }

                // Check if already assigned
                var exists = await _context.UserRoles
                    .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

                if (exists)
                {
                    return BadRequest(new { success = false, message = "User already has this role" });
                }

                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    AssignedAt = DateTime.UtcNow
                };

                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = userRole,
                    message = "Role assigned to user successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Remove role from user
        /// DELETE /api/role/{roleId}/users/{userId}
        /// </summary>
        [HttpDelete("{roleId}/users/{userId}")]
        public async Task<IActionResult> RemoveFromUser(int roleId, int userId)
        {
            try
            {
                var userRole = await _context.UserRoles
                    .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

                if (userRole == null)
                {
                    return NotFound(new { success = false, message = "User role assignment not found" });
                }

                _context.UserRoles.Remove(userRole);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Role removed from user successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get users with specific role
        /// GET /api/role/{roleId}/users
        /// </summary>
        [HttpGet("{roleId}/users")]
        public async Task<IActionResult> GetUsersWithRole(int roleId)
        {
            try
            {
                var users = await _context.UserRoles
                    .Where(ur => ur.RoleId == roleId)
                    .Include(ur => ur.User)
                    .Select(ur => new
                    {
                        userId = ur.User!.Id,
                        username = ur.User.Username,
                        fullName = ur.User.FullName,
                        email = ur.User.Email,
                        department = ur.User.Department,
                        assignedAt = ur.AssignedAt
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = users, count = users.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }

    // DTOs for Role Management
    public class RoleCreateDto
    {
        public string RoleCode { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class RoleUpdateDto
    {
        public string RoleCode { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
