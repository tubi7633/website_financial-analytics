using FinancialAnalytic.Shared.Models;

namespace FinancialAnalytic.Shared.Services
{
    public interface IUserService
    {
        public Task<List<User>> GetAllUsersAsync();
        public Task<User> GetUserByIdAsync(int userId);
        public Task<User> GetUserByEmailAsync(string email);
        public Task<string> GetEmailByUserAsync(int userId);
        public Task<string> GetPasswordByUserAsync(int userId);

        public Task<User> AddUserAsync(User user);
        public Task UpdateUserAsync(User user);
        public Task DeleteUserAsync(User user);
    }
}
