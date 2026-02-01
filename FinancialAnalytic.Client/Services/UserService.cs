using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using System.Net.Http.Json;

namespace FinancialAnalytic.Client.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _http;
        public UserService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }
        public async Task<User> AddUserAsync(User user)
        {
            var response = await _http.PostAsJsonAsync("User/AddUserAsync", user);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<User>();
        }

        public Task DeleteUserAsync(User user)
        {
            throw new NotImplementedException();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _http.GetFromJsonAsync<List<User>>("User/GetAllUsersAsync");
        }

        public Task<string> GetEmailByUserAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetPasswordByUserAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _http.GetFromJsonAsync<User>($"User/GetUserByEmailAsync?email={Uri.EscapeDataString(email)}");
        }

        public Task<User> GetUserByIdAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateUserAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
