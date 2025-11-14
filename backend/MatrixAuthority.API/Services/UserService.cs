using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Models;
using BCryptNet = BCrypt.Net.BCrypt;

namespace MatrixAuthority.API.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(User user, string password)
        {
            // Check if username or email already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == user.Username || u.Email == user.Email);
            
            if (existingUser != null)
            {
                throw new InvalidOperationException("Username or email already exists");
            }

            // Hash the password
            user.PasswordHash = BCryptNet.HashPassword(password);
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Don't return the password hash
            user.PasswordHash = string.Empty;
            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.PasswordHash = string.Empty; // Don't return password hash
            }
            return user;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
            
            if (user != null)
            {
                user.PasswordHash = string.Empty; // Don't return password hash
            }
            return user;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            
            // Don't return password hashes
            foreach (var user in users)
            {
                user.PasswordHash = string.Empty;
            }
            
            return users;
        }

        public async Task<User> UpdateUserAsync(int id, User user)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
            {
                throw new ArgumentException("User not found");
            }

            // Check if username or email is being changed to an existing value (other than current user)
            var duplicateUser = await _context.Users
                .FirstOrDefaultAsync(u => (u.Username == user.Username || u.Email == user.Email) && u.Id != id);
            
            if (duplicateUser != null)
            {
                throw new InvalidOperationException("Username or email already exists");
            }

            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.FullName = user.FullName;
            existingUser.Position = user.Position;
            existingUser.Department = user.Department;
            existingUser.IsActive = user.IsActive;
            existingUser.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            existingUser.PasswordHash = string.Empty; // Don't return password hash
            return existingUser;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            // In a real application, you might want to soft delete
            // For now, let's just deactivate the user
            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
            
            if (user == null)
            {
                return false;
            }

            return BCryptNet.Verify(password, user.PasswordHash);
        }
    }
}