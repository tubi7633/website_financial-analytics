using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IGoalService
    {
        public Task<List<Goal>> GetGoalsByUserAsync(int userId);
        public Task<Goal> GetGoalByIdAsync(int id);
        public Task AddGoalAsync(Goal goal);
        public Task UpdateGoalAsync(Goal goal);
        public Task DeleteGoalAsync(int id);
    }
}
