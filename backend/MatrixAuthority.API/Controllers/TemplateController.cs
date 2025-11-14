using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Models;
using MatrixAuthority.API.Services;

namespace MatrixAuthority.API.Controllers
{
    [ApiController]
    [Route("api/templates")]
    public class TemplateController : ControllerBase
    {
        private readonly ITemplateService _templateService;

        public TemplateController(ITemplateService templateService)
        {
            _templateService = templateService;
        }

        [HttpPost]
        public async Task<ActionResult<ApprovalTemplate>> CreateTemplate([FromBody] ApprovalTemplate template)
        {
            try
            {
                var result = await _templateService.CreateTemplateAsync(template);
                return CreatedAtAction(nameof(GetTemplateById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApprovalTemplate>>> GetAllTemplates()
        {
            var templates = await _templateService.GetAllTemplatesAsync();
            return Ok(templates);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprovalTemplate>> GetTemplateById(int id)
        {
            var template = await _templateService.GetTemplateByIdAsync(id);
            if (template == null)
            {
                return NotFound();
            }
            return Ok(template);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApprovalTemplate>> UpdateTemplate(int id, [FromBody] ApprovalTemplate template)
        {
            try
            {
                var result = await _templateService.UpdateTemplateAsync(id, template);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTemplate(int id)
        {
            var result = await _templateService.DeleteTemplateAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok(new { message = "Template deleted successfully" });
        }

        [HttpPost("{id}/steps")]
        public async Task<ActionResult<ApprovalTemplateStep>> AddTemplateStep(int id, [FromBody] ApprovalTemplateStep step)
        {
            try
            {
                var result = await _templateService.AddTemplateStepAsync(id, step);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}/steps/{stepId}")]
        public async Task<ActionResult<ApprovalTemplateStep>> UpdateTemplateStep(int id, int stepId, [FromBody] ApprovalTemplateStep step)
        {
            try
            {
                var result = await _templateService.UpdateTemplateStepAsync(id, stepId, step);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}/steps/{stepId}")]
        public async Task<ActionResult> DeleteTemplateStep(int id, int stepId)
        {
            var result = await _templateService.DeleteTemplateStepAsync(id, stepId);
            if (!result)
            {
                return NotFound();
            }
            return Ok(new { message = "Template step deleted successfully" });
        }
    }
}