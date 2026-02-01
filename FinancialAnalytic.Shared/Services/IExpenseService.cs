using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IExpenseService
    {
        public Task<List<Expense>> GetExpensesByUserAsync(int userId);
        public Task<Expense> GetExpenseByIdAsync(int id);
        public Task AddExpenseAsync(Expense expense);
        public Task UpdateExpenseAsync(Expense expense);
        public Task DeleteExpenseAsync(int expenseId);

    }
}
