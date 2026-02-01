using FinancialAnalytic.Client.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.TransactionPages
{
    public partial class CurrencyAnalysis
    {
        [Parameter] public int UserId { get; set; }
        [Parameter] public decimal NetBalance { get; set; }
        [Inject] CurrencyService CurrencyService { get; set; }
        public string BaseCurrency { get; set; } = "EUR";
        public string TargetCurrency { get; set; } = "TRY";
        public decimal Percentage { get; set; } = 50;
        public DateTime? PastDate { get; set; } = DateTime.Today.AddDays(-30);

        private decimal ProfitOrLoss { get; set; }
        private bool ResultVisible { get; set; }

        private List<string> ChartLabels { get; set; } = new();
        public string[][] ChartData { get; set; }
        private Dictionary<DateTime, decimal> HistoricalData { get; set; } = new();

        private readonly List<ChartSeries> series = new List<ChartSeries>();
        private string[] xAxisLabels;
        private readonly ChartOptions options = new();

        private readonly int multiplier = 1;

        private async Task CalculateProfit()
        {
            var pastRate = await CurrencyService.GetRateAsync(BaseCurrency, TargetCurrency, (DateTime)PastDate!);
            var currentRate = await CurrencyService.GetRateAsync(BaseCurrency, TargetCurrency, DateTime.Today);

            var amountToConvert = NetBalance * (Percentage / 100);
            var foreignCurrency = amountToConvert / pastRate;
            var valueToday = foreignCurrency * currentRate;

            ProfitOrLoss = valueToday - amountToConvert;
            ResultVisible = true;

            // Get historical data
            HistoricalData.Clear();
            var startDate = DateTime.Today.AddDays(-360);
            for (int i = 0; i < 12; i++)
            {
                var data = await CurrencyService.GetHistoricalRatesAsync(BaseCurrency, TargetCurrency, startDate.AddDays(i*30), DateTime.Today);
                HistoricalData.Add(
                     startDate.AddDays(i*30),
                     data
                );
            }
            // Prepare chart data
            ChartLabels.Clear();
            ChartLabels = HistoricalData.Keys
                .OrderBy(d => d)
                .Select(d => d.ToString("MM"))
                .ToList();

            
            xAxisLabels = ChartLabels.ToArray();

            series.Clear();
            series.Add(
                new ChartSeries
                {
                        Name = $"Price Flow (x{multiplier})",
                        Data = HistoricalData
                            .OrderBy(kvp => kvp.Key)
                            .Select(kvp => Convert.ToDouble(kvp.Value * multiplier))
                            .ToArray()
                });

            options.YAxisTicks = 1;
        }
    }
}
