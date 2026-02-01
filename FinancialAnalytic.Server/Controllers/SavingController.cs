using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SavingController : ISavingService
    {
        private AnalyticDbContext _context;
        public SavingController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost($"{nameof(AddSavingAsync)}")]
        public async Task AddSavingAsync(Saving Saving)
        {
            await _context.Savings.AddAsync(Saving);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteSavingAsync/{SavingId}")]
        public async Task DeleteSavingAsync(int SavingId)
        {
            var Saving = await _context.Savings.FindAsync(SavingId);
            if (Saving == null) return;
            _context.Savings.Remove(Saving);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetSavingByIdAsync)}")]
        public async Task<Saving> GetSavingByIdAsync(int id)
        {
            var Saving = await _context.Savings.Where(x => x.SavingId == id).FirstOrDefaultAsync<Saving>();
            if (Saving == null) return new Saving();
            else return Saving;
        }

        [HttpGet($"{nameof(GetSavingsByUserAsync)}")]
        public async Task<List<Saving>> GetSavingsByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Savings.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Saving>();
            else return res;
        }

        [HttpPut($"{nameof(UpdateSavingAsync)}")]
        public async Task UpdateSavingAsync(Saving Saving)
        {
            var affectedRows = await _context.Savings
                .Where(i => i.SavingId == Saving.SavingId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.Type, Saving.Type)
                .SetProperty(i => i.Amount, Saving.Amount)
                .SetProperty(i => i.InterestRate, Saving.InterestRate)
                .SetProperty(i => i.StartDate, Saving.StartDate)
            );
        }
    }
}
