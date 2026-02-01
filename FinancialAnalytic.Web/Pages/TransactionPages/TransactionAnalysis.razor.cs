using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Models.SideModels;
using System.Text.RegularExpressions;
using FinancialAnalytic.Shared.AdviceModels;

namespace FinancialAnalytic.Web.Pages.TransactionPages
{
    public partial class TransactionAnalysis
    {
        [Parameter] public int UserId { get; set; }

        [Inject] public IRecommendationService RecommendationService { get; set; }
        [Inject] public NavigationManager Navigation {  get; set; }

        [Inject] public ILoanService LoanService { get; set; }
        [Inject] public ISavingService SavingService { get; set; }

        [Inject] public ITransactionService TransactionService { get; set; }

        [Inject] public IAdviceEngineService AdviceEngineService { get; set; }

        [Inject] public IUserProfileService UserProfileService { get; set; }

        private List<Transaction> transactions = new List<Transaction>();
        private List<Loan> loans = new List<Loan>();
        private List<Saving> savings = new List<Saving>();
        private decimal totalAmount;
        private decimal totalLoan;
        private decimal totalSaving;
        private int savingPrediction;
        private decimal income;
        private decimal expense;
        private decimal netBalance;

        private string[] chartLabels;
        private List<ChartSeries> series = new List<ChartSeries>();

        private List<LoanRecoveryResult> loanRecoveries = new List<LoanRecoveryResult>();

        private string investmentRecommendation;
        private List<InvestmentProjection> investmentProjections = new List<InvestmentProjection>();

        private List<AccountTransaction> accountTransactions = new List<AccountTransaction>();
        private List<CardTransaction> cardTransactions = new List<CardTransaction>();
        private readonly List<TransactionInput> transactionPredictions = new List<TransactionInput>();

        private InvestmentProjection investmentProjection = new InvestmentProjection();

        private List<string> adviceMessages;
        
        private int Index = -1;
        private double[] pieInputData;
        private string[] pieInputLabels;


        protected async override Task OnInitializedAsync()
        {
            transactions = await TransactionService.GetTransactionsByUserAsync(UserId);
            loans = await LoanService.GetLoansByUserAsync(UserId);
            savings = await SavingService.GetSavingsByUserAsync(UserId);

            foreach (var transaction in transactions)
            {
                if (transaction.IsCredit)
                {
                    income += transaction.Amount;
                    totalAmount += transaction.Amount;
                }
                else
                {
                    expense += transaction.Amount;
                    totalAmount -= transaction.Amount;
                }
            }
            foreach(var loan in loans)
            {
                totalLoan += loan.RemainingAmount;
            }
            foreach (var saving in savings)
            {
                totalSaving += saving.Amount;
            }

            netBalance = totalAmount + totalSaving - totalLoan;

            //saving analysis
            savingPrediction = (int) await RecommendationService.PredictSavingStar((float) (totalAmount + totalSaving - totalLoan));

            // Group by date
            var grouped = transactions
                .GroupBy(t => t.TransactionDate.Date)
                .OrderBy(g => g.Key)
                .ToList();

            // Prepare labels (x-axis)
            chartLabels = grouped
                .Select(g => g.Key.ToString("MMM d")) // e.g., "Jul 10"
                .ToArray();

            var transactionData = new List<double>();
            double cumSum = 0;
            foreach (var group in grouped)
            {
                cumSum += group.Sum(t => t.IsCredit ? (double)t.Amount : (double)(-t.Amount));
                transactionData.Add(cumSum);
            }

            series.Add(
            new ChartSeries
            {
                Name = "Price flow",
                Data = transactionData.ToArray()
            }
            );

            //loan recovery
            loanRecoveries = await RecommendationService.RecoverLoan(loans);

            //investment recommendation
            var predictionInput = new InvestmentInput
            {
                MonthlyIncome = (float)income,
                MonthlyExpenses = (float)expense,
                CurrentSavings = (float)totalSaving,
                InvestmentRecommendation = ""
            };
            investmentRecommendation = await RecommendationService.PredictInvestment(predictionInput);

            var investment = new Investment()
            {
                InvestmentId = 0,
                Amount = (income + totalSaving - expense),
                CurrentValue = 0,
                InvestmentDate = DateTime.Now.AddYears(-5),
                Type = investmentRecommendation,
                UserId = 0
            };
            List<Investment> investments = new List<Investment>();
            investments.Add(investment);
            investmentProjection = (await RecommendationService.AnalyzeInvestments(investments)).FirstOrDefault();

            investmentRecommendation = Regex.Replace(investmentRecommendation, "(?<!^)([A-Z])", " $1");

            //transaction analysis
            accountTransactions = await TransactionService.GetAccountTransactionsByUserAsync(UserId);
            cardTransactions = await TransactionService.GetCardTransactionsByUserAsync(UserId);
            foreach (var accountTransaction in accountTransactions)
            {
                TransactionInput transactionInput = new()
                {
                    TransactionType = accountTransaction.AccountTransactionType,
                    Amount = (float)accountTransaction.Amount,
                    Category = "MoneyTransfer",
                    RecommendedAction = ""
                };

                var prediction = await RecommendationService.PredictTransaction(transactionInput);
                transactionInput.Category = "Money Transfer";
                transactionInput.RecommendedAction = prediction;
                transactionInput.RecommendedAction = Regex.Replace(transactionInput.RecommendedAction, "(?<!^)([A-Z])", " $1");
                transactionPredictions.Add(transactionInput);
            }
            foreach(var cardTransaction in cardTransactions)
            {
                TransactionInput transactionInput = new()
                {
                    TransactionType = cardTransaction.CardTransactionType,
                    Amount = (float)cardTransaction.Amount,
                    Category = MCCCode.FromCode(cardTransaction.MCC).Name,
                    RecommendedAction = ""
                };

                var prediction = await RecommendationService.PredictTransaction(transactionInput);
                transactionInput.Category = MCCCode.FromCode(cardTransaction.MCC).Description;
                transactionInput.RecommendedAction = prediction;
                transactionInput.RecommendedAction = Regex.Replace(transactionInput.RecommendedAction, "(?<!^)([A-Z])", " $1");
                transactionPredictions.Add(transactionInput);
            }
            
            //prepare ratios
            var bundle = new TransactionBundle
            {
                AccountTransactions = accountTransactions,
                CardTransactions = cardTransactions
            };
            var ratios = await UserProfileService.GetRatios(bundle);

            //advices on transactions
            await GenerateAdvice(ratios);
            
            //generate pie chart for expenses
            GeneratePieChart(ratios);
        }

        private void GeneratePieChart(Dictionary<string, double> ratios)
        {
            var filtered = ratios
                .Where(r => r.Value > 0) // remove 0% categories
                .OrderByDescending(r => r.Value)
                .ToList();

            pieInputLabels = filtered
                .Select(r => Regex.Replace(r.Key.Replace("Ratio", ""), "(?<!^)([A-Z])", " $1"))
                .ToArray();

            pieInputData = filtered
                .Select(r => Math.Round(r.Value * 100, 2)) // convert to percentage (optional)
                .ToArray();
        }

        private async Task GenerateAdvice(Dictionary<string,double> ratios)
        {
            var profile = new UserProfile
            {
                SavingsRate = (double)((income - expense)/income),
                EntertainmentRatio = ratios["EntertainmentRatio"],
                FoodRatio = ratios["FoodRatio"],
                SubscriptionRatio = ratios["SubscriptionRatio"],
                CashflowGap = (double)(income - expense),
                TransportationRatio = ratios["TransportationRatio"]
            };

            adviceMessages = await AdviceEngineService.Evaluate(profile);
        }
    }
}
