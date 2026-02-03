using Backend.Models;

namespace Backend.Services
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(string email, string password);
        Task<(string Token, User User)> LoginAsyncWithUser(string email, string password);
        Task ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        string CreateToken(User user);
    }
}