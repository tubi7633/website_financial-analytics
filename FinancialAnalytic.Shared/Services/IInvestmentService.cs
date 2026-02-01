using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IInvestmentService
    {
        public Task<List<Investment>> GetInvestmentsByUserAsync(int  userId);
        public Task<Investment> GetInvestmentByIdAsync(int id);
        public Task AddInvestmentAsync(Investment investment);
        public Task UpdateInvestmentAsync(Investment investment);
        public Task DeleteInvestmentAsync(int id);
    }
}
