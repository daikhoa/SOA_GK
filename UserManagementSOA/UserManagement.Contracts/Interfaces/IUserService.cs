using UserManagement.Contracts.Models;

namespace UserManagement.Contracts.Interfaces
{
    public interface IUserService
    {
        Task<AuthResult> RegisterAsync(string username, string password);
        Task<AuthResult> LoginAsync(string username, string password);
        Task<bool> AssignRoleAsync(int userId, string roleName);
        Task<User> GetUserByIdAsync(int userId);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Token { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
    }
}