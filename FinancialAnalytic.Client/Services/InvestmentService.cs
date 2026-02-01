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
    public class InvestmentService : IInvestmentService
    {
        private readonly HttpClient _http;
        public InvestmentService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddInvestmentAsync(Investment investment)
        {
            await _http.PostAsJsonAsync<Investment>("Investment/AddInvestmentAsync", investment);
        }

        public async Task DeleteInvestmentAsync(int investmentId)
        {
            await _http.DeleteAsync($"Investment/DeleteInvestmentAsync/{investmentId}");
        }

        public async Task<Investment> GetInvestmentByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Investment>($"Investment/GetInvestmentByIdAsync?id={id}");
            if (res == null) return new Investment();
            else return res;
        }

        public async Task<List<Investment>> GetInvestmentsByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Investment>>($"Investment/GetInvestmentsByUserAsync?userId={userId}");
            if (res == null) return new List<Investment>();
            else return res;
        }

        public async Task UpdateInvestmentAsync(Investment investment)
        {
            await _http.PutAsJsonAsync("Investment/UpdateInvestmentAsync", investment);
        }
    }
}
