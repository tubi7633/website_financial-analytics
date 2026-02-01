using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.LoanPages
{
    public partial class LoanEditPage
    {
        [Parameter] public int userId { get; set; }
        [Parameter] public int loanId { get; set; }

        [Inject] public ILoanService LoanService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private Loan? loan;

        protected override async Task OnInitializedAsync()
        {
            loan = await LoanService.GetLoanByIdAsync(loanId);
        }

        private async Task UpdateLoan()
        {
            await LoanService.UpdateLoanAsync(loan!);
            Navigation.NavigateTo($"/loan/{userId}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/loan/{userId}");
        }
    }
}
