using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.ExpensePages
{
    public partial class ExpenseAddPage
    {
        [Parameter]
        public int id { get; set; }

        private Expense expense = new();

        [Inject]
        public IExpenseService ExpenseService { get; set; }

        protected override void OnInitialized()
        {
            expense.UserId = id;
        }

        private async Task HandleValidSubmit()
        {
            await ExpenseService.AddExpenseAsync(expense);
            Navigation.NavigateTo($"/expense/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/expense/{id}");
        }
    }
}
