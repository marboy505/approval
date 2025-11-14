using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MatrixAuthority.API.Controllers
{
    /// <summary>
    /// Approval Group Management Controller
    /// Manages approval groups for BPM (GROUP type approval)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalGroupController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ApprovalGroupController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all approval groups
        /// GET /api/approvalgroup
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isActive)
        {
            try
            {
                var query = _context.ApprovalGroups.AsQueryable();

                if (isActive.HasValue)
                {
                    query = query.Where(g => g.IsActive == isActive.Value);
                }

                var groups = await query
                    .Include(g => g.GroupMembers)
                    .OrderBy(g => g.GroupName)
                    .ToListAsync();

                var result = groups.Select(g => new
                {
                    g.Id,
                    g.GroupCode,
                    g.GroupName,
                    g.Description,
                    g.IsActive,
                    g.CreatedAt,
                    memberCount = g.GroupMembers.Count
                });

                return Ok(new { success = true, data = result, count = groups.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get group by ID
        /// GET /api/approvalgroup/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var group = await _context.ApprovalGroups
                    .Include(g => g.GroupMembers)
                        .ThenInclude(gm => gm.User)
                    .FirstOrDefaultAsync(g => g.Id == id);

                if (group == null)
                {
                    return NotFound(new { success = false, message = "Group not found" });
                }

                return Ok(new { success = true, data = group });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create new approval group
        /// POST /api/approvalgroup
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApprovalGroupCreateDto dto)
        {
            try
            {
                // Validate group code uniqueness
                var exists = await _context.ApprovalGroups
                    .AnyAsync(g => g.GroupCode == dto.GroupCode);

                if (exists)
                {
                    return BadRequest(new { success = false, message = "Group code already exists" });
                }

                var group = new ApprovalGroup
                {
                    GroupCode = dto.GroupCode,
                    GroupName = dto.GroupName,
                    Description = dto.Description,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.ApprovalGroups.Add(group);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = group,
                    message = "Approval group created successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Update approval group
        /// PUT /api/approvalgroup/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ApprovalGroupUpdateDto dto)
        {
            try
            {
                var group = await _context.ApprovalGroups.FindAsync(id);
                if (group == null)
                {
                    return NotFound(new { success = false, message = "Group not found" });
                }

                // Check if new group code is taken
                if (dto.GroupCode != group.GroupCode)
                {
                    var exists = await _context.ApprovalGroups
                        .AnyAsync(g => g.GroupCode == dto.GroupCode && g.Id != id);

                    if (exists)
                    {
                        return BadRequest(new { success = false, message = "Group code already exists" });
                    }
                }

                group.GroupCode = dto.GroupCode;
                group.GroupName = dto.GroupName;
                group.Description = dto.Description;
                group.IsActive = dto.IsActive;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = group,
                    message = "Approval group updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Delete approval group
        /// DELETE /api/approvalgroup/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var group = await _context.ApprovalGroups
                    .Include(g => g.GroupMembers)
                    .FirstOrDefaultAsync(g => g.Id == id);

                if (group == null)
                {
                    return NotFound(new { success = false, message = "Group not found" });
                }

                // Check if group has members
                if (group.GroupMembers.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Cannot delete group that has members. Remove all members first."
                    });
                }

                _context.ApprovalGroups.Remove(group);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Approval group deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Add member to group
        /// POST /api/approvalgroup/{groupId}/members/{userId}
        /// </summary>
        [HttpPost("{groupId}/members/{userId}")]
        public async Task<IActionResult> AddMember(int groupId, int userId)
        {
            try
            {
                // Validate group exists
                var group = await _context.ApprovalGroups.FindAsync(groupId);
                if (group == null)
                {
                    return NotFound(new { success = false, message = "Group not found" });
                }

                // Validate user exists
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "User not found" });
                }

                // Check if already a member
                var exists = await _context.GroupMembers
                    .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == userId);

                if (exists)
                {
                    return BadRequest(new { success = false, message = "User is already a member of this group" });
                }

                var groupMember = new GroupMember
                {
                    GroupId = groupId,
                    UserId = userId,
                    JoinedAt = DateTime.UtcNow
                };

                _context.GroupMembers.Add(groupMember);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = groupMember,
                    message = "Member added to group successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Remove member from group
        /// DELETE /api/approvalgroup/{groupId}/members/{userId}
        /// </summary>
        [HttpDelete("{groupId}/members/{userId}")]
        public async Task<IActionResult> RemoveMember(int groupId, int userId)
        {
            try
            {
                var groupMember = await _context.GroupMembers
                    .FirstOrDefaultAsync(gm => gm.GroupId == groupId && gm.UserId == userId);

                if (groupMember == null)
                {
                    return NotFound(new { success = false, message = "Group membership not found" });
                }

                _context.GroupMembers.Remove(groupMember);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Member removed from group successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get members of a group
        /// GET /api/approvalgroup/{groupId}/members
        /// </summary>
        [HttpGet("{groupId}/members")]
        public async Task<IActionResult> GetGroupMembers(int groupId)
        {
            try
            {
                var members = await _context.GroupMembers
                    .Where(gm => gm.GroupId == groupId)
                    .Include(gm => gm.User)
                    .Select(gm => new
                    {
                        userId = gm.User!.Id,
                        username = gm.User.Username,
                        fullName = gm.User.FullName,
                        email = gm.User.Email,
                        department = gm.User.Department,
                        joinedAt = gm.JoinedAt
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = members, count = members.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }

    // DTOs for Approval Group Management
    public class ApprovalGroupCreateDto
    {
        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class ApprovalGroupUpdateDto
    {
        public string GroupCode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
