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
    public class IncomeService : IIncomeService
    {
        private readonly HttpClient _http;
        public IncomeService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }
        public async Task AddIncomeAsync(Income income)
        {
            await _http.PostAsJsonAsync<Income>("Income/AddIncomeAsync", income);
        }

        public async Task DeleteIncomeAsync(int incomeId)
        {
            await _http.DeleteAsync($"Income/DeleteIncomeAsync/{incomeId}");
        }

        public async Task<Income> GetIncomeByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Income>($"Income/GetIncomeByIdAsync?id={id}");
            if (res == null) return new Income();
            else return res;
        }

        public async Task<List<Income>> GetIncomesByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Income>>($"Income/GetIncomesByUserAsync?userId={userId}");
            if (res == null) return new List<Income>();
            else return res;
        }

        public async Task UpdateIncomeAsync(Income income)
        {
            await _http.PutAsJsonAsync("Income/UpdateIncomeAsync", income);
        }
    }
}
