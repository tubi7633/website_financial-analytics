using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.IncomePages
{
    public partial class IncomeEditPage
    {
        [Parameter] public int userId { get; set; }
        [Parameter] public int incomeId { get; set; }

        [Inject] public IIncomeService IncomeService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private Income? income;

        protected override async Task OnInitializedAsync()
        {
            income = await IncomeService.GetIncomeByIdAsync(incomeId);
        }

        private async Task UpdateIncome()
        {
            await IncomeService.UpdateIncomeAsync(income!);
            Navigation.NavigateTo($"/income/{userId}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/income/{userId}");
        }

    }
}
