namespace MatrixAuthority.API.Services
{
    public interface IUserService
    {
        Task<Models.User> CreateUserAsync(Models.User user, string password);
        Task<Models.User?> GetUserByIdAsync(int id);
        Task<Models.User?> GetUserByUsernameAsync(string username);
        Task<IEnumerable<Models.User>> GetAllUsersAsync();
        Task<Models.User> UpdateUserAsync(int id, Models.User user);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> ValidateUserAsync(string username, string password);
    }
}