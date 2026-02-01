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
    public class LoanService : ILoanService
    {
        private readonly HttpClient _http;
        public LoanService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddLoanAsync(Loan loan)
        {
            await _http.PostAsJsonAsync<Loan>("Loan/AddLoanAsync", loan);
        }

        public async Task DeleteLoanAsync(int loanId)
        {
            await _http.DeleteAsync($"Loan/DeleteLoanAsync/{loanId}");
        }

        public async Task<Loan> GetLoanByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Loan>($"Loan/GetLoanByIdAsync?id={id}");
            if (res == null) return new Loan();
            else return res;
        }

        public async Task<List<Loan>> GetLoansByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Loan>>($"Loan/GetLoansByUserAsync?userId={userId}");
            if (res == null) return new List<Loan>();
            else return res;
        }

        public async Task UpdateLoanAsync(Loan loan)
        {
            await _http.PutAsJsonAsync("Loan/UpdateLoanAsync", loan);
        }
    }
}
