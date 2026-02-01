using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TransactionController : ITransactionService
    {
        private AnalyticDbContext _context;
        public TransactionController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetTransactionsByUserAsync/{userId}")]
        public async Task<List<Transaction>> GetTransactionsByUserAsync(int userId)
        {
            var response = await _context.Transactions.Where(x => x.UserId == userId).ToListAsync();
            return response;
        }

        [HttpGet("GetAccountTransactionsByUserAsync/{userId}")]
        public async Task<List<AccountTransaction>> GetAccountTransactionsByUserAsync(int userId)
        {
            return await _context.Transactions
                    .OfType<AccountTransaction>()
                    .Where(x => x.UserId == userId)
                    .ToListAsync();
        }

        [HttpGet("GetCardTransactionsByUserAsync/{userId}")]
        public async Task<List<CardTransaction>> GetCardTransactionsByUserAsync(int userId)
        {
            return await _context.Transactions
                    .OfType<CardTransaction>()
                    .Where(x => x.UserId == userId)
                    .ToListAsync();
        }
    }
}
