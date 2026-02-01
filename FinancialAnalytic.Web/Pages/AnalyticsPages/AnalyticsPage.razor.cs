using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.AnalyticsPages
{
    public partial class AnalyticsPage
    {
        [Parameter] public int userId { get; set; }
        private string? incomePrediction;
        private string? expensePrediction;
        private decimal totalIncome;
        private decimal totalExpense;
        private decimal totalSaving;
        private List<Income> incomes = new List<Income>();
        private List<Expense> expenses = new List<Expense>();
        private List<Saving> savings = new List<Saving>();
        private List<Investment> investments = new List<Investment>();
        private List<Loan> loans = new List<Loan>();
        private decimal calculatedSaving;
        private string investmentRecommendation;
        private List<InvestmentProjection> investmentProjections = new List<InvestmentProjection>();
        private List<LoanRecoveryResult> loanRecoveries = new List<LoanRecoveryResult>();

        [Inject] public IRecommendationService RecommendationService { get; set; }
        [Inject] public IIncomeService IncomeService { get; set; }
        [Inject] public IExpenseService ExpenseService { get; set; }
        [Inject] public ISavingService SavingService { get; set; }
        [Inject] public IInvestmentService InvestmentService { get; set; }
        [Inject] public ILoanService LoanService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            incomes = await IncomeService.GetIncomesByUserAsync(userId);
            expenses = await ExpenseService.GetExpensesByUserAsync(userId);
            savings = await SavingService.GetSavingsByUserAsync(userId);
            investments = await InvestmentService.GetInvestmentsByUserAsync(userId);
            loans = await LoanService.GetLoansByUserAsync(userId);

            foreach (var income in incomes) {
                totalIncome += income.Amount;
            }
            foreach (var expense in expenses)
            {
                totalExpense+= expense.Amount;
            }
            foreach (var saving in savings)
            {
                totalSaving += saving.Amount;
            }

            //income
            incomePrediction = await RecommendationService.PredictIncome(totalIncome);

            //expenses
            expensePrediction = await RecommendationService.PredictExpense(totalExpense);

            //saving
            calculatedSaving = totalIncome - totalExpense;

            //loan recovery
            loanRecoveries = await RecommendationService.RecoverLoan(loans);

            //investment recommendation
            var predictionInput = new InvestmentInput
            {
                MonthlyIncome = (float) totalIncome,
                MonthlyExpenses = (float) totalExpense,
                CurrentSavings = (float) (totalSaving + calculatedSaving),
                InvestmentRecommendation = ""
            };
            investmentRecommendation = await RecommendationService.PredictInvestment(predictionInput);

            //current investment analysis
            investmentProjections = await RecommendationService.AnalyzeInvestments(investments);

        }

        private Color GetTextColor(decimal val)
        {
            if (val > 0)
                return Color.Success;   // green
            else if (val < 0)
                return Color.Error;     // red
            else
                return Color.Default;   // default (black or theme-dependent)
        }
    }
}
