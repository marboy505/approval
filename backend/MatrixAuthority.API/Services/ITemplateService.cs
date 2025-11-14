namespace MatrixAuthority.API.Services
{
    public interface ITemplateService
    {
        Task<Models.ApprovalTemplate> CreateTemplateAsync(Models.ApprovalTemplate template);
        Task<Models.ApprovalTemplate?> GetTemplateByIdAsync(int id);
        Task<IEnumerable<Models.ApprovalTemplate>> GetAllTemplatesAsync();
        Task<Models.ApprovalTemplate> UpdateTemplateAsync(int id, Models.ApprovalTemplate template);
        Task<bool> DeleteTemplateAsync(int id);
        Task<Models.ApprovalTemplateStep> AddTemplateStepAsync(int templateId, Models.ApprovalTemplateStep step);
        Task<Models.ApprovalTemplateStep> UpdateTemplateStepAsync(int templateId, int stepId, Models.ApprovalTemplateStep step);
        Task<bool> DeleteTemplateStepAsync(int templateId, int stepId);
    }
}