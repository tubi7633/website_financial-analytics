using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IUserProfileService
    {
        public Task<Dictionary<string,double>> GetRatios(TransactionBundle input);

    }
}
