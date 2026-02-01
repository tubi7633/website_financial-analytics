using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface ISavingService
    {
        public Task<List<Saving>> GetSavingsByUserAsync(int  userId);
        public Task<Saving> GetSavingByIdAsync(int id);
        public Task AddSavingAsync(Saving saving);
        public Task UpdateSavingAsync(Saving saving);
        public Task DeleteSavingAsync(int id);

    }
}
