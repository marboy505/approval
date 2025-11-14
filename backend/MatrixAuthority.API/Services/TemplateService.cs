using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public class TemplateService : ITemplateService
    {
        private readonly ApplicationDbContext _context;

        public TemplateService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApprovalTemplate> CreateTemplateAsync(ApprovalTemplate template)
        {
            template.CreatedAt = DateTime.UtcNow;
            template.UpdatedAt = DateTime.UtcNow;

            _context.ApprovalTemplates.Add(template);
            await _context.SaveChangesAsync();

            return template;
        }

        public async Task<ApprovalTemplate?> GetTemplateByIdAsync(int id)
        {
            return await _context.ApprovalTemplates
                .Include(at => at.Steps)
                .ThenInclude(ats => ats.AssignedApprover)
                .FirstOrDefaultAsync(at => at.Id == id);
        }

        public async Task<IEnumerable<ApprovalTemplate>> GetAllTemplatesAsync()
        {
            return await _context.ApprovalTemplates
                .Where(at => at.IsActive)
                .ToListAsync();
        }

        public async Task<ApprovalTemplate> UpdateTemplateAsync(int id, ApprovalTemplate template)
        {
            var existingTemplate = await _context.ApprovalTemplates.FindAsync(id);
            if (existingTemplate == null)
            {
                throw new ArgumentException("Template not found");
            }

            existingTemplate.Name = template.Name;
            existingTemplate.Description = template.Description;
            existingTemplate.IsActive = template.IsActive;
            existingTemplate.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingTemplate;
        }

        public async Task<bool> DeleteTemplateAsync(int id)
        {
            var template = await _context.ApprovalTemplates
                .Include(at => at.Steps)
                .FirstOrDefaultAsync(at => at.Id == id);
                
            if (template == null)
            {
                return false;
            }

            // Check if template is used by any approval request
            var approvalRequestCount = await _context.ApprovalRequests
                .CountAsync(ar => ar.TemplateId == id);
                
            if (approvalRequestCount > 0)
            {
                throw new InvalidOperationException("Cannot delete template in use by approval requests");
            }

            _context.ApprovalTemplateSteps.RemoveRange(template.Steps);
            _context.ApprovalTemplates.Remove(template);
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ApprovalTemplateStep> AddTemplateStepAsync(int templateId, ApprovalTemplateStep step)
        {
            var template = await _context.ApprovalTemplates.FindAsync(templateId);
            if (template == null)
            {
                throw new ArgumentException("Template not found");
            }

            step.TemplateId = templateId;
            step.CreatedAt = DateTime.UtcNow;

            _context.ApprovalTemplateSteps.Add(step);
            await _context.SaveChangesAsync();

            return step;
        }

        public async Task<ApprovalTemplateStep> UpdateTemplateStepAsync(int templateId, int stepId, ApprovalTemplateStep step)
        {
            var existingStep = await _context.ApprovalTemplateSteps
                .FirstOrDefaultAsync(ats => ats.Id == stepId && ats.TemplateId == templateId);
                
            if (existingStep == null)
            {
                throw new ArgumentException("Template step not found");
            }

            existingStep.StepNumber = step.StepNumber;
            existingStep.ApproverRole = step.ApproverRole;
            existingStep.ApproverUserId = step.ApproverUserId;
            existingStep.Required = step.Required;
            existingStep.IsParallel = step.IsParallel;

            await _context.SaveChangesAsync();

            return existingStep;
        }

        public async Task<bool> DeleteTemplateStepAsync(int templateId, int stepId)
        {
            var step = await _context.ApprovalTemplateSteps
                .FirstOrDefaultAsync(ats => ats.Id == stepId && ats.TemplateId == templateId);
                
            if (step == null)
            {
                return false;
            }

            _context.ApprovalTemplateSteps.Remove(step);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}