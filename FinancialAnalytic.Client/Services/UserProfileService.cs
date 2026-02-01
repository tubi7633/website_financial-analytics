using FinancialAnalytic.Shared.AdviceModels;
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
    public class UserProfileService : IUserProfileService
    {
        private readonly HttpClient _http;
        public UserProfileService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }
        public async Task<Dictionary<string, double>> GetRatios(TransactionBundle input)
        {
            var response = await _http.PostAsJsonAsync("UserProfile/GetRatios", input);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Dictionary<string, double>>();
        }
    }
}
