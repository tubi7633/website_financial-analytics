using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.InvestmentPages
{
    public partial class InvestmentEditPage
    {
        [Parameter] public int userId { get; set; }
        [Parameter] public int InvestmentId { get; set; }

        [Inject] public IInvestmentService InvestmentService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private Investment? investment;

        protected override async Task OnInitializedAsync()
        {
            investment = await InvestmentService.GetInvestmentByIdAsync(InvestmentId);
        }

        private async Task UpdateInvestment()
        {
            await InvestmentService.UpdateInvestmentAsync(investment!);
            Navigation.NavigateTo($"/investment/{userId}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/investment/{userId}");
        }
    }
}
