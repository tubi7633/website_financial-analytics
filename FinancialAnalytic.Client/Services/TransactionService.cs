using FinancialAnalytic.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using FinancialAnalytic.Shared.Models;

namespace FinancialAnalytic.Client.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly HttpClient _http;
        public TransactionService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task<List<AccountTransaction>> GetAccountTransactionsByUserAsync(int userId)
        {
            return await _http.GetFromJsonAsync<List<AccountTransaction>>($"Transaction/GetAccountTransactionsByUserAsync/{userId}");
        }

        public async Task<List<CardTransaction>> GetCardTransactionsByUserAsync(int userId)
        {
            return await _http.GetFromJsonAsync<List<CardTransaction>>($"Transaction/GetCardTransactionsByUserAsync/{userId}");
        }

        public async Task<List<Transaction>> GetTransactionsByUserAsync(int userId)
        {
            var response = await _http.GetFromJsonAsync<List<Transaction>>($"Transaction/GetTransactionsByUserAsync/{userId}");
            return response;
        }
    }
}
