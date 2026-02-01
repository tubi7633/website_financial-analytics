using Microsoft.ML.Data;

namespace MLAnalyticsApp.InvestmentAnalytics
{
    public class InvestmentTrainingInput
    {
        [LoadColumn(0)]
        public float MonthlyIncome { get; set; }

        [LoadColumn(1)]
        public float MonthlyExpenses { get; set; }

        [LoadColumn(2)]
        public float CurrentSavings { get; set; }

        // Optional: Only needed for training
        [LoadColumn(3)]
        public string InvestmentRecommendation { get; set; }
    }
}