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
    public class ExpenseService : IExpenseService
    {
        private readonly HttpClient _http;
        public ExpenseService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddExpenseAsync(Expense expense)
        {
            await _http.PostAsJsonAsync<Expense>("Expense/AddExpenseAsync", expense);
        }

        public async Task DeleteExpenseAsync(int expenseId)
        {
            await _http.DeleteAsync($"Expense/DeleteExpenseAsync/{expenseId}");
        }

        public async Task<Expense> GetExpenseByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Expense>($"Expense/GetExpenseByIdAsync?id={id}");
            if (res == null) return new Expense();
            else return res;
        }

        public async Task<List<Expense>> GetExpensesByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Expense>>($"Expense/GetExpensesByUserAsync?userId={userId}");
            if (res == null) return new List<Expense>();
            else return res;
        }

        public async Task UpdateExpenseAsync(Expense expense)
        {
            await _http.PutAsJsonAsync("Expense/UpdateExpenseAsync", expense);
        }
    }
}
