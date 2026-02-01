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
    public class GoalController : IGoalService
    {
        private AnalyticDbContext _context;
        public GoalController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost($"{nameof(AddGoalAsync)}")]
        public async Task AddGoalAsync(Goal goal)
        {
            await _context.Goals.AddAsync(goal);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteGoalAsync/{goalId}")]
        public async Task DeleteGoalAsync(int goalId)
        {
            var goal = await _context.Goals.FindAsync(goalId);
            if (goal == null) return;
            _context.Goals.Remove(goal);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetGoalByIdAsync)}")]
        public async Task<Goal> GetGoalByIdAsync(int id)
        {
            var goal = await _context.Goals.Where(x => x.GoalId == id).FirstOrDefaultAsync<Goal>();
            if (goal == null) return new Goal();
            else return goal;
        }

        [HttpGet($"{nameof(GetGoalsByUserAsync)}")]
        public async Task<List<Goal>> GetGoalsByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Goals.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Goal>();
            else return res;
        }

        [HttpPut($"{nameof(UpdateGoalAsync)}")]
        public async Task UpdateGoalAsync(Goal goal)
        {
            var affectedRows = await _context.Goals
                .Where(i => i.GoalId == goal.GoalId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.GoalName, goal.GoalName)
                .SetProperty(i => i.TargetAmount, goal.TargetAmount)
                .SetProperty(i => i.TargetDate, goal.TargetDate)
                .SetProperty(i => i.Balance, goal.Balance)
            );
        }
    }
}
