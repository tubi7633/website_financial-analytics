using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IRecommendationService
    {
        public Task<List<Recommendation>> GetRecommendationsByUserAsync(int userId);
        public Task<Recommendation> GetRecommendationByIdAsync(int id);
        public Task AddRecommendationAsync(Recommendation recommendation);
        public Task UpdateRecommendationAsync(Recommendation recommendation);
        public Task DeleteRecommendationAsync(int id);
        public Task<string> PredictIncome(decimal amount);
        public Task<string> PredictExpense(decimal amount);
        public Task<string> PredictInvestment(InvestmentInput input);
        public Task<List<InvestmentProjection>> AnalyzeInvestments(List<Investment> investments);
        public Task<List<LoanRecoveryResult>> RecoverLoan(List<Loan> loans);
        public Task<float> PredictSavingStar(float amount);
        public Task<string> PredictTransaction(TransactionInput input);
    }
}
