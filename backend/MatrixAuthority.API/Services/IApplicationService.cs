namespace MatrixAuthority.API.Services
{
    public interface IApplicationService
    {
        Task<Models.Application> CreateApplicationAsync(Models.Application application);
        Task<Models.Application?> GetApplicationByIdAsync(int id);
        Task<IEnumerable<Models.Application>> GetAllApplicationsAsync();
        Task<Models.Application> UpdateApplicationAsync(int id, Models.Application application);
        Task<bool> DeleteApplicationAsync(int id);
    }
}