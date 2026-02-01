using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IIncomeService
    {
        public Task<List<Income>> GetIncomesByUserAsync(int userId);
        public Task<Income> GetIncomeByIdAsync(int id);
        public Task AddIncomeAsync(Income income);
        public Task UpdateIncomeAsync(Income income);
        public Task DeleteIncomeAsync(int incomeId);
    }
}
