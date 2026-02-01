using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdviceEngineController : IAdviceEngineService
    {
        private AnalyticDbContext _context;
        public AdviceEngineController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddFinancialRule")]
        public async Task AddFinancialRule(FinancialRule rule)
        {
            await _context.FinancialRules.AddAsync(rule);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteFinancialRule/{id}")]
        public async Task DeleteFinancialRule(int id)
        {
            var rule = await _context.FinancialRules.FindAsync(id);
            if (rule == null) return;
            _context.FinancialRules.Remove(rule);
            await _context.SaveChangesAsync();
        }

        [HttpGet("GetAllRules")]
        public async Task<List<FinancialRule>> GetAllRules()
        {
            var result = await _context.FinancialRules.ToListAsync();
            return (result.IsNullOrEmpty()) ? new List<FinancialRule>() : result;
        }

        [HttpPut("UpdateFinancialRule")]
        public async Task UpdateFinancialRule(FinancialRule rule)
        {
            var affectedRows = await _context.FinancialRules
                .Where(i => i.Id == rule.Id)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.Feature, rule.Feature)
                .SetProperty(i => i.Threshold, rule.Threshold)
                .SetProperty(i => i.Comparison, rule.Comparison)
                .SetProperty(i => i.Advice, rule.Advice)
            );
        }

        [HttpGet("GetFinancialRuleById")]
        public async Task<FinancialRule> GetFinancialRuleById(int id)
        {
            var rule = await _context.FinancialRules.Where(x => x.Id == id).FirstOrDefaultAsync<FinancialRule>();
            if (rule == null) return new FinancialRule();
            else return rule;
        }

        [HttpPost("Evaluate")]
        public Task<List<string>> Evaluate(UserProfile profile)
        {
            throw new NotImplementedException();
        }
    }
}
