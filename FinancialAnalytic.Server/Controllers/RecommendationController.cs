using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Server.MLModels;
using FinancialAnalytic.Server.Services;
using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MLAnalyticsApp;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RecommendationController : IRecommendationService
    {
        private AnalyticDbContext _context;
        public RecommendationController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost($"{nameof(AddRecommendationAsync)}")]
        public async Task AddRecommendationAsync(Recommendation Recommendation)
        {
            await _context.Recommendations.AddAsync(Recommendation);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteRecommendationAsync/{RecommendationId}")]
        public async Task DeleteRecommendationAsync(int RecommendationId)
        {
            var Recommendation = await _context.Recommendations.FindAsync(RecommendationId);
            if (Recommendation == null) return;
            _context.Recommendations.Remove(Recommendation);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetRecommendationByIdAsync)}")]
        public async Task<Recommendation> GetRecommendationByIdAsync(int id)
        {
            var Recommendation = await _context.Recommendations.Where(x => x.RecommendationId == id).FirstOrDefaultAsync<Recommendation>();
            if (Recommendation == null) return new Recommendation();
            else return Recommendation;
        }

        [HttpGet($"{nameof(GetRecommendationsByUserAsync)}")]
        public async Task<List<Recommendation>> GetRecommendationsByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Recommendations.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Recommendation>();
            else return res;
        }

        [HttpPut($"{nameof(UpdateRecommendationAsync)}")]
        public async Task UpdateRecommendationAsync(Recommendation Recommendation)
        {
            var affectedRows = await _context.Recommendations
                .Where(i => i.RecommendationId == Recommendation.RecommendationId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.RecommendationText, Recommendation.RecommendationText)
                .SetProperty(i => i.Category, Recommendation.Category)
                .SetProperty(i => i.CreatedAt, Recommendation.CreatedAt)
            );
        }

        [HttpPost("PredictIncome")]
        public Task<string> PredictIncome([FromBody] decimal amount)
        {
            var sampleData = new AnalyticsModel.ModelInput()
            {
                Col0 = (float) amount
            };

            var result = AnalyticsModel.Predict(sampleData);
            var outcome = result.PredictedLabel == 1 ? "Good" : "Bad";
            return Task.FromResult(outcome);
        }

        [HttpPost("PredictExpense")]
        public Task<string> PredictExpense([FromBody] decimal amount)
        {
            //Load sample data
            var sampleData = new ExpenseModel.ModelInput()
            {
                Col0 = (float) amount,
            };

            //Load model and predict output
            var result = ExpenseModel.Predict(sampleData);
            var outcome = result.PredictedLabel == 1 ? "Bad" : "Good";
            return Task.FromResult(outcome);

        }

        [HttpPost("PredictInvestment")]
        public Task<string> PredictInvestment([FromBody] InvestmentInput input)
        {
            var recommendation = InvestmentModel.Predict(input);
            return Task.FromResult(recommendation);
        }

        [HttpPost("AnalyzeInvestments")]
        public Task<List<InvestmentProjection>> AnalyzeInvestments([FromBody] List<Investment> investments)
        {
            var projections = investments.Select(investment =>
                InvestmentSimulator.Simulate(investment)).ToList();

            return Task.FromResult(projections);
        }

        [HttpPost("RecoverLoan")]
        public Task<List<LoanRecoveryResult>> RecoverLoan([FromBody] List<Loan> loans)
        {
            var recoveryLoans = new List<LoanRecoveryResult>();
            foreach (var loan in loans)
            {
                recoveryLoans.Add(LoanRecoveryCalculator.CalculateRecovery(loan));
            }
            return Task.FromResult(recoveryLoans);
        }

        [HttpPost("PredictSavingStar")]
        public Task<float> PredictSavingStar([FromBody] float amount)
        {
            //Load sample data
            var sampleData = new SavingStarAnalysis.ModelInput()
            {
                Savings_balance = amount,
                Star_rating = 0,
            };

            //Load model and predict output
            var result = SavingStarAnalysis.Predict(sampleData);
            var outcome = result.PredictedLabel;
            return Task.FromResult(outcome);
        }

        [HttpPost("PredictTransaction")]
        public Task<string> PredictTransaction([FromBody] TransactionInput input)
        {
            //Load sample data
            var sampleData = new TransactionAnalysis.ModelInput()
            {
                TransactionType = input.TransactionType,
                Amount = input.Amount,
                Category = input.Category
            };

            //Load model and predict output
            var result = TransactionAnalysis.Predict(sampleData);
            var outcome = result.PredictedLabel; 
            return Task.FromResult(outcome);
        }
    }
}
