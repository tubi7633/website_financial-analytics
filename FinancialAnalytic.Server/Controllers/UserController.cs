using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : IUserService
    {
        private AnalyticDbContext _context;
        public UserController(AnalyticDbContext context)
        {
            _context = context;
        }
        
        [HttpPost($"/User/{nameof(AddUserAsync)}")]
        public async Task<User> AddUserAsync(User user)
        {
            var result = await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return result.Entity;
        }

        [HttpPost($"/User/{nameof(DeleteUserAsync)}")]
        public async Task DeleteUserAsync(User user)
        {
            await _context.Users.ExecuteDeleteAsync<User>();
            await _context.SaveChangesAsync();
        }

        [HttpGet($"/User/{nameof(GetAllUsersAsync)}")]
        public async Task<List<User>> GetAllUsersAsync()
        {
            var result = await _context.Users.ToListAsync();
            return result;
        }

        [HttpGet($"/User/{nameof(GetEmailByUserAsync)}")]
        public Task<string> GetEmailByUserAsync(int userId)
        {
            throw new NotImplementedException();
        }

        [HttpGet($"/User/{nameof(GetPasswordByUserAsync)}")]
        public Task<string> GetPasswordByUserAsync(int userId)
        {
            throw new NotImplementedException();
        }


        [HttpGet($"/User/{nameof(GetUserByEmailAsync)}")]
        public async Task<User> GetUserByEmailAsync(string email)
        {
            var result = await _context.Users.FirstOrDefaultAsync<User>(u => u.Email == email);
            return result;
        }

        [HttpGet($"/User/{nameof(GetUserByIdAsync)}")]
        public Task<User> GetUserByIdAsync(int userId)
        {
            throw new NotImplementedException();
        }

        [HttpPost($"/User/{nameof(UpdateUserAsync)}")]
        public Task UpdateUserAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
