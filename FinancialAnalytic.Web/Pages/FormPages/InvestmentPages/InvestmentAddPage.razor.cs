using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.InvestmentPages
{
    public partial class InvestmentAddPage
    {
        [Parameter]
        public int id { get; set; }

        private Investment investment = new();

        [Inject]
        public IInvestmentService InvestmentService { get; set; }

        protected override void OnInitialized()
        {
            investment.UserId = id;
        }

        private async Task HandleValidSubmit()
        {
            await InvestmentService.AddInvestmentAsync(investment);
            Navigation.NavigateTo($"/investment/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/investment/{id}");
        }
    }
}
