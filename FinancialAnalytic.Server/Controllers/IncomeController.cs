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
    public class IncomeController : IIncomeService
    {
        private AnalyticDbContext _context;
        public IncomeController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpGet($"{nameof(GetIncomesByUserAsync)}")]
        public async Task<List<Income>> GetIncomesByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Incomes.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Income>();
            else return res;
        }

        [HttpPost($"{nameof(AddIncomeAsync)}")]
        public async Task AddIncomeAsync(Income income)
        {
            await _context.Incomes.AddAsync(income);
            await _context.SaveChangesAsync();
        }

        [HttpPut($"{nameof(UpdateIncomeAsync)}")]
        public async Task UpdateIncomeAsync(Income income)
        {
            var affectedRows = await _context.Incomes
                .Where(i => i.IncomeId == income.IncomeId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.Source, income.Source)
                .SetProperty(i => i.Amount, income.Amount)
                .SetProperty(i => i.ReceivedAt, income.ReceivedAt)
            );
        }

        [HttpDelete("DeleteIncomeAsync/{incomeId}")]
        public async Task DeleteIncomeAsync(int incomeId)
        {
            var income = await _context.Incomes.FindAsync(incomeId);
            if (income == null) return;
            _context.Incomes.Remove(income);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetIncomeByIdAsync)}")]
        public async Task<Income> GetIncomeByIdAsync(int id)
        {
            var income = await _context.Incomes.Where(x => x.IncomeId == id).FirstOrDefaultAsync<Income>();
            if (income == null) return new Income();
            else return income;
        }
    }
}
