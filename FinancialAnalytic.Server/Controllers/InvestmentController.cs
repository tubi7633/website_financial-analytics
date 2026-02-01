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
    public class InvestmentController : IInvestmentService
    {
        private AnalyticDbContext _context;
        public InvestmentController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost($"{nameof(AddInvestmentAsync)}")]
        public async Task AddInvestmentAsync(Investment investment)
        {
            await _context.Investments.AddAsync(investment);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteInvestmentAsync/{InvestmentId}")]
        public async Task DeleteInvestmentAsync(int InvestmentId)
        {
            var Investment = await _context.Investments.FindAsync(InvestmentId);
            if (Investment == null) return;
            _context.Investments.Remove(Investment);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetInvestmentByIdAsync)}")]
        public async Task<Investment> GetInvestmentByIdAsync(int id)
        {
            var Investment = await _context.Investments.Where(x => x.InvestmentId == id).FirstOrDefaultAsync<Investment>();
            if (Investment == null) return new Investment();
            else return Investment;
        }

        [HttpGet($"{nameof(GetInvestmentsByUserAsync)}")]
        public async Task<List<Investment>> GetInvestmentsByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Investments.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Investment>();
            else return res;
        }

        [HttpPut($"{nameof(UpdateInvestmentAsync)}")]
        public async Task UpdateInvestmentAsync(Investment Investment)
        {
            var affectedRows = await _context.Investments
                .Where(i => i.InvestmentId == Investment.InvestmentId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.Type, Investment.Type)
                .SetProperty(i => i.Amount, Investment.Amount)
                .SetProperty(i => i.InvestmentDate, Investment.InvestmentDate)
                .SetProperty(i => i.CurrentValue, Investment.CurrentValue)
            );
        }
    }
}