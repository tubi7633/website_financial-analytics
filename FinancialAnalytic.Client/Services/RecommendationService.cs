using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Client.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly HttpClient _http;
        public RecommendationService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddRecommendationAsync(Recommendation recommendation)
        {
            await _http.PostAsJsonAsync<Recommendation>("Recommendation/AddRecommendationAsync", recommendation);
        }

        public async Task DeleteRecommendationAsync(int recommendationId)
        {
            await _http.DeleteAsync($"Recommendation/DeleteRecommendationAsync/{recommendationId}");
        }

        public async Task<Recommendation> GetRecommendationByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Recommendation>($"Recommendation/GetRecommendationByIdAsync?id={id}");
            if (res == null) return new Recommendation();
            else return res;
        }

        public async Task<List<Recommendation>> GetRecommendationsByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Recommendation>>($"Recommendation/GetRecommendationsByUserAsync?userId={userId}");
            if (res == null) return new List<Recommendation>();
            else return res;
        }

        public async Task UpdateRecommendationAsync(Recommendation recommendation)
        {
            await _http.PutAsJsonAsync("Recommendation/UpdateRecommendationAsync", recommendation);
        }

        public async Task<string> PredictIncome(decimal amount)
        {
            var response = await _http.PostAsJsonAsync("Recommendation/PredictIncome", amount);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> PredictExpense(decimal amount)
        {
            var response = await _http.PostAsJsonAsync("Recommendation/PredictExpense", amount);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> PredictInvestment(InvestmentInput input)
        {
            var response = await _http.PostAsJsonAsync("Recommendation/PredictInvestment", input);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<List<InvestmentProjection>> AnalyzeInvestments(List<Investment> investments)
        {
            var response = await _http.PostAsJsonAsync("Recommendation/AnalyzeInvestments", investments);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<InvestmentProjection>>();
        }

        public async Task<List<LoanRecoveryResult>> RecoverLoan(List<Loan> loans)
        {
            var response = await _http.PostAsJsonAsync("Recommendation/RecoverLoan", loans);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<LoanRecoveryResult>>();
        }

        public async Task<float> PredictSavingStar(float amount)
        {
            var response = await _http.PostAsJsonAsync($"Recommendation/PredictSavingStar", amount);
            response.EnsureSuccessStatusCode();
            var stringResult = await response.Content.ReadAsStringAsync();
            return int.Parse(stringResult);
        }

        public async Task<string> PredictTransaction(TransactionInput input)
        {
            var response = await _http.PostAsJsonAsync($"Recommendation/PredictTransaction", input);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
