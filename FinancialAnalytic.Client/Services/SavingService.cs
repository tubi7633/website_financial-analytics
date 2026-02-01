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
    public class SavingService : ISavingService
    {
        private readonly HttpClient _http;
        public SavingService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddSavingAsync(Saving saving)
        {
            await _http.PostAsJsonAsync<Saving>("Saving/AddSavingAsync", saving);
        }

        public async Task DeleteSavingAsync(int savingId)
        {
            await _http.DeleteAsync($"Saving/DeleteSavingAsync/{savingId}");
        }

        public async Task<Saving> GetSavingByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Saving>($"Saving/GetSavingByIdAsync?id={id}");
            if (res == null) return new Saving();
            else return res;
        }

        public async Task<List<Saving>> GetSavingsByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Saving>>($"Saving/GetSavingsByUserAsync?userId={userId}");
            if (res == null) return new List<Saving>();
            else return res;
        }

        public async Task UpdateSavingAsync(Saving saving)
        {
            await _http.PutAsJsonAsync("Saving/UpdateSavingAsync", saving);
        }
    }
}
