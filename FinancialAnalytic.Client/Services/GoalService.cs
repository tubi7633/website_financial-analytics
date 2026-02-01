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
    public class GoalService : IGoalService
    {
        private readonly HttpClient _http;
        public GoalService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddGoalAsync(Goal goal)
        {
            await _http.PostAsJsonAsync<Goal>("Goal/AddGoalAsync", goal);
        }

        public async Task DeleteGoalAsync(int goalId)
        {
            await _http.DeleteAsync($"Goal/DeleteGoalAsync/{goalId}");
        }

        public async Task<Goal> GetGoalByIdAsync(int id)
        {
            var res = await _http.GetFromJsonAsync<Goal>($"Goal/GetGoalByIdAsync?id={id}");
            if (res == null) return new Goal();
            else return res;
        }

        public async Task<List<Goal>> GetGoalsByUserAsync(int userId)
        {
            var res = await _http.GetFromJsonAsync<List<Goal>>($"Goal/GetGoalsByUserAsync?userId={userId}");
            if (res == null) return new List<Goal>();
            else return res;
        }

        public async Task UpdateGoalAsync(Goal goal)
        {
            await _http.PutAsJsonAsync("Goal/UpdateGoalAsync", goal);
        }
    }
}
