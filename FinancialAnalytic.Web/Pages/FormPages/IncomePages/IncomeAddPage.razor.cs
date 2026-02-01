using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components.Forms;

namespace FinancialAnalytic.Web.Pages.FormPages.IncomePages
{
    public partial class IncomeAddPage
    {
        [Parameter]
        public int id { get; set; }

        private Income income = new();

        [Inject]
        public IIncomeService IncomeService { get; set; }

        protected override void OnInitialized()
        {
            income.UserId = id;
        }

        private async Task HandleValidSubmit()
        {
            await IncomeService.AddIncomeAsync(income);
            Navigation.NavigateTo($"/income/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/income/{id}");
        }
    }
}
