using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface ILoanService
    {
        public Task<List<Loan>> GetLoansByUserAsync(int userId);
        public Task<Loan> GetLoanByIdAsync(int id);
        public Task AddLoanAsync(Loan loan);
        public Task UpdateLoanAsync(Loan loan);
        public Task DeleteLoanAsync(int id);
        
    }
}
