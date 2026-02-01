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
    public class ExpenseController : IExpenseService
    {
        private AnalyticDbContext _context;
        public ExpenseController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost($"{nameof(AddExpenseAsync)}")]
        public async Task AddExpenseAsync(Expense expense)
        {
            await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteExpenseAsync/{expenseId}")]
        public async Task DeleteExpenseAsync(int expenseId)
        {
            var expense = await _context.Expenses.FindAsync(expenseId);
            if (expense == null) return;
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetExpenseByIdAsync)}")]
        public async Task<Expense> GetExpenseByIdAsync(int id)
        {
            var expense = await _context.Expenses.Where(x => x.ExpenseId == id).FirstOrDefaultAsync<Expense>();
            if (expense == null) return new Expense();
            else return expense;
        }

        [HttpGet($"{nameof(GetExpensesByUserAsync)}")]
        public async Task<List<Expense>> GetExpensesByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Expenses.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Expense>();
            else return res;
        }

        [HttpPut($"{nameof(UpdateExpenseAsync)}")]
        public async Task UpdateExpenseAsync(Expense expense)
        {
            var affectedRows = await _context.Expenses
                .Where(i => i.ExpenseId == expense.ExpenseId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.Category, expense.Category)
                .SetProperty(i => i.Description, expense.Description)
                .SetProperty(i => i.Amount, expense.Amount)
                .SetProperty(i => i.ExpenseDate, expense.ExpenseDate)
            );
        }
    }
}
