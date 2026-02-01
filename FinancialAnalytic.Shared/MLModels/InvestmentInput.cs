using Microsoft.ML.Data;

namespace FinancialAnalytic.Shared.MLModels
{
    public class InvestmentInput
    {
        [ColumnName("MonthlyIncome")]
        public float MonthlyIncome { get; set; }

        [ColumnName("MonthlyExpenses")]
        public float MonthlyExpenses { get; set; }

        [ColumnName("CurrentSavings")]
        public float CurrentSavings { get; set; }

        [ColumnName("InvestmentRecommendation")]
        public string InvestmentRecommendation { get; set; }
    }
}
