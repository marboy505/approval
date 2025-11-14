using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MatrixAuthority.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkflowRuleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkflowRuleController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all workflow rules
        /// GET /api/workflowrule
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? applicationId)
        {
            try
            {
                var query = _context.WorkflowRules
                    .Include(r => r.Application)
                    .AsQueryable();

                if (applicationId.HasValue)
                {
                    query = query.Where(r => r.ApplicationId == applicationId.Value);
                }

                var rules = await query
                    .OrderBy(r => r.Priority)
                    .ToListAsync();

                return Ok(new { success = true, data = rules });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get rule by ID
        /// GET /api/workflowrule/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var rule = await _context.WorkflowRules
                    .Include(r => r.Application)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rule == null)
                {
                    return NotFound(new { success = false, message = "Rule not found" });
                }

                return Ok(new { success = true, data = rule });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create new workflow rule
        /// POST /api/workflowrule
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkflowRule rule)
        {
            try
            {
                rule.CreatedAt = DateTime.UtcNow;
                rule.UpdatedAt = DateTime.UtcNow;

                _context.WorkflowRules.Add(rule);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = rule,
                    message = "Workflow rule created successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Update workflow rule
        /// PUT /api/workflowrule/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkflowRule rule)
        {
            try
            {
                var existingRule = await _context.WorkflowRules.FindAsync(id);
                if (existingRule == null)
                {
                    return NotFound(new { success = false, message = "Rule not found" });
                }

                existingRule.TransactionType = rule.TransactionType;
                existingRule.Priority = rule.Priority;
                existingRule.Conditions = rule.Conditions;
                existingRule.ActionType = rule.ActionType;
                existingRule.ActionDetails = rule.ActionDetails;
                existingRule.IsActive = rule.IsActive;
                existingRule.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    data = existingRule,
                    message = "Workflow rule updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Delete workflow rule
        /// DELETE /api/workflowrule/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var rule = await _context.WorkflowRules.FindAsync(id);
                if (rule == null)
                {
                    return NotFound(new { success = false, message = "Rule not found" });
                }

                _context.WorkflowRules.Remove(rule);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Workflow rule deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
