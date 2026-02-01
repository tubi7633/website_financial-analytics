using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Models;

namespace FinancialAnalytic.Server.Services
{
    public static class InvestmentSimulator
    {
        public static float GetGrowthRate(string type) =>
            type switch
            {
                "StockMarket" => 0.12f,
                "MutualFund" => 0.08f,
                "FixedDeposit" => 0.06f,
                "EmergencyFund" => 0.03f,
                _ => 0.04f
            };

        public static string GetRiskLevel(string type) =>
            type switch
            {
                "StockMarket" => "High",
                "MutualFund" => "Medium",
                "FixedDeposit" => "Low",
                "EmergencyFund" => "Very Low",
                _ => "Medium"
            };

        public static InvestmentProjection Simulate(Investment investment)
        {
            var rate = GetGrowthRate(investment.Type);
            float years = (float)((DateTime.Now - investment.InvestmentDate).TotalDays / 365.0);
            float futureValue = (float)investment.Amount * (float)Math.Pow(1+rate, years);

            return new InvestmentProjection
            {
                InvestmentType = investment.Type,
                OriginalAmount = (float)investment.Amount,
                ProjectedAmount = (float)Math.Round(futureValue, 2),
                GrowthRate = rate,
                RiskLevel = GetRiskLevel(investment.Type)
            };
        }
    }

}
