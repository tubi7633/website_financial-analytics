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
    public class AdviceEngineService : IAdviceEngineService
    {
        private readonly HttpClient _http;

        public AdviceEngineService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }
        private readonly List<FinancialRule> _rules;

        public async Task<List<string>> Evaluate(UserProfile profile)
        {
            var rules = await GetAllRules();

            List<string> adviceList = new();

            foreach (var rule in rules)
            {
                var value = typeof(UserProfile).GetProperty(rule.Feature)?.GetValue(profile);

                if (value is double doubleVal)
                {
                    if (rule.Comparison == "<" && doubleVal < rule.Threshold)
                        adviceList.Add(rule.Advice);
                    else if (rule.Comparison == ">" && doubleVal > rule.Threshold)
                        adviceList.Add(rule.Advice);
                    else if (rule.Comparison == "==" && doubleVal == rule.Threshold)
                        adviceList.Add(rule.Advice);
                }
                else if (value is int intVal)
                {
                    if (rule.Comparison == "<" && intVal < rule.Threshold)
                        adviceList.Add(rule.Advice);
                    else if (rule.Comparison == ">" && intVal > rule.Threshold)
                        adviceList.Add(rule.Advice);
                    else if (rule.Comparison == "==" && intVal == rule.Threshold)
                        adviceList.Add(rule.Advice);
                }
            }

            return await Task.FromResult(adviceList);
        }

        public async Task<List<FinancialRule>> GetAllRules()
        {
            return await _http.GetFromJsonAsync<List<FinancialRule>>("AdviceEngine/GetAllRules");
        }

        public async Task AddFinancialRule(FinancialRule rule)
        {
            await _http.PostAsJsonAsync("AdviceEngine/AddFinancialRule", rule);
        }

        public async Task UpdateFinancialRule(FinancialRule rule)
        {
            await _http.PutAsJsonAsync("AdviceEngine/UpdateFinancialRule", rule);
        }

        public async Task DeleteFinancialRule(int id)
        {
            await _http.DeleteAsync($"AdviceEngine/DeleteFinancialRule/{id}");
        }

        public async Task<FinancialRule> GetFinancialRuleById(int id)
        {
            var res = await _http.GetFromJsonAsync<FinancialRule>($"AdviceEngine/GetFinancialRuleById?id={id}");
            if (res == null) return new FinancialRule();
            else return res;
        }
    }

}
