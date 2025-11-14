using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly ApplicationDbContext _context;

        public ApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Application> CreateApplicationAsync(Application application)
        {
            // Check if application with this name already exists
            var existingApp = await _context.Applications
                .FirstOrDefaultAsync(a => a.Name == application.Name);
                
            if (existingApp != null)
            {
                throw new InvalidOperationException("Application with this name already exists");
            }

            application.CreatedAt = DateTime.UtcNow;

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            return application;
        }

        public async Task<Application?> GetApplicationByIdAsync(int id)
        {
            return await _context.Applications.FindAsync(id);
        }

        public async Task<IEnumerable<Application>> GetAllApplicationsAsync()
        {
            return await _context.Applications
                .Where(a => a.IsActive)
                .ToListAsync();
        }

        public async Task<Application> UpdateApplicationAsync(int id, Application application)
        {
            var existingApp = await _context.Applications.FindAsync(id);
            if (existingApp == null)
            {
                throw new ArgumentException("Application not found");
            }

            // Check if name is being changed to an existing one
            if (application.Name != existingApp.Name)
            {
                var duplicateApp = await _context.Applications
                    .FirstOrDefaultAsync(a => a.Name == application.Name);
                    
                if (duplicateApp != null)
                {
                    throw new InvalidOperationException("Application with this name already exists");
                }
            }

            existingApp.Name = application.Name;
            existingApp.Description = application.Description;
            existingApp.WebhookUrl = application.WebhookUrl;
            existingApp.IsActive = application.IsActive;

            await _context.SaveChangesAsync();

            return existingApp;
        }

        public async Task<bool> DeleteApplicationAsync(int id)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null)
            {
                return false;
            }

            // Check if application has active relationships that prevent deletion
            var approvalRequestCount = await _context.ApprovalRequests
                .CountAsync(ar => ar.ApplicationId == id);
                
            if (approvalRequestCount > 0)
            {
                throw new InvalidOperationException("Cannot delete application in use by approval requests");
            }

            // For safety, we'll just deactivate instead of hard delete
            application.IsActive = false;
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}