using System.Net.Http.Json;


namespace FinancialAnalytic.Client.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _http;

        public CurrencyService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://api.frankfurter.app/");
        }

        public async Task<decimal> GetRateAsync(string baseCurrency, string targetCurrency, DateTime date)
        {
            var url = $"https://api.frankfurter.app/{date:yyyy-MM-dd}?from={baseCurrency}&to={targetCurrency}";
            var response = await _http.GetFromJsonAsync<FrankfurterResponse>(url);

            if (response == null || response.Rates == null || !response.Rates.TryGetValue(targetCurrency, out var rate))
                throw new InvalidOperationException($"Exchange rate not available for {baseCurrency} to {targetCurrency} on {date:yyyy-MM-dd}.");

            return rate;
        }

        public class FrankfurterResponse
        {
            public Dictionary<string, decimal> Rates { get; set; }
        }


        /*
        public async Task<decimal> GetRateAsync(string baseCurrency, string targetCurrency, DateTime date)
        {
            var url = $"https://api.exchangerate.host/{date:yyyy-MM-dd}?base={baseCurrency}&symbols={targetCurrency}";
            var response = await _http.GetFromJsonAsync<ExchangeRateResponse>(url);
            return response?.Rates[targetCurrency] ?? 0;
        }
        */

        private class ExchangeRateResponse
        {
            public Dictionary<string, decimal> Rates { get; set; }
        }

        public async Task<decimal> GetHistoricalRatesAsync(string baseCurrency, string targetCurrency, DateTime startDate, DateTime endDate)
        {
            //var url = $"https://api.frankfurter.dev/v1/timeseries?start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}&base={baseCurrency}&symbols={targetCurrency}";
            var url = $"https://api.frankfurter.dev/v1/{startDate.ToString("yyyy-MM-dd")}?base={baseCurrency}&symbols={targetCurrency}";
            try
            {
                var response = await _http.GetFromJsonAsync<ExchangeRateResponse>(url);

                return response?.Rates?.GetValueOrDefault(targetCurrency) ?? 0m;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0m;
            }
        }
    }

}
