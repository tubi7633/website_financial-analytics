using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancialAnalytic.Shared.Models;

namespace FinancialAnalytic.Shared.Services
{
    public interface ITransactionService
    {
        public Task<List<Transaction>> GetTransactionsByUserAsync(int userId);
        public Task<List<AccountTransaction>> GetAccountTransactionsByUserAsync(int userId);
        public Task<List<CardTransaction>> GetCardTransactionsByUserAsync(int userId);
    }
}
