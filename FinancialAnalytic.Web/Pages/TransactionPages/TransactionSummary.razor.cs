using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.TransactionPages
{
    public partial class TransactionSummary
    {
        [Parameter] public int userId { get; set; }

        [Inject] public NavigationManager Navigation { get; set; }

        [Inject] public ILoanService LoanService { get; set; }
        private List<Loan> loans = new List<Loan>();
        private decimal totalLoan;

        [Inject] public ISavingService SavingService { get; set; }
        private List<Saving> savings = new List<Saving>();
        private decimal totalSaving;

        [Inject] public ITransactionService TransactionService { get; set; }

        private List<Transaction> transactions = new List<Transaction>();
        private List<AccountTransaction> accountTransactions = new List<AccountTransaction>();
        private List<CardTransaction> cardTransactions = new List<CardTransaction>();

        protected async override Task OnInitializedAsync()
        {
            //transactions
            transactions = await TransactionService.GetTransactionsByUserAsync(userId);
            accountTransactions = await TransactionService.GetAccountTransactionsByUserAsync(userId);
            cardTransactions = await TransactionService.GetCardTransactionsByUserAsync(userId);

            //loans
            loans = await LoanService.GetLoansByUserAsync(userId);
            foreach (var loan in loans)
            {
                totalLoan += loan.RemainingAmount;
            }

            //savings
            savings = await SavingService.GetSavingsByUserAsync(userId);
            foreach(var saving in savings)
            {
                totalSaving += saving.Amount;
            }
        } 
    }
}
