using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IAdviceEngineService
    {
        public Task<List<FinancialRule>> GetAllRules();

        public Task AddFinancialRule(FinancialRule rule);
        public Task UpdateFinancialRule(FinancialRule rule);
        public Task DeleteFinancialRule(int id);
        public Task<FinancialRule> GetFinancialRuleById(int id);
        public Task<List<string>> Evaluate(UserProfile profile);
    }
}
