using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.LoanPages
{
    public partial class LoanAddPage
    {
        [Parameter]
        public int id { get; set; }

        private Loan loan = new();

        [Inject]
        public ILoanService LoanService { get; set; }

        protected override void OnInitialized()
        {
            loan.UserId = id;
        }

        private async Task HandleValidSubmit()
        {
            await LoanService.AddLoanAsync(loan);
            Navigation.NavigateTo($"/loan/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/loan/{id}");
        }
    }
}
