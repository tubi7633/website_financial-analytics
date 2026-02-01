using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.ExpensePages
{
    public partial class ExpenseEditPage
    {
        [Parameter] public int userId { get; set; }
        [Parameter] public int expenseId { get; set; }

        [Inject] public IExpenseService ExpenseService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private Expense? expense;

        protected override async Task OnInitializedAsync()
        {
            expense = await ExpenseService.GetExpenseByIdAsync(expenseId);
        }

        private async Task UpdateExpense()
        {
            await ExpenseService.UpdateExpenseAsync(expense!);
            Navigation.NavigateTo($"/expense/{userId}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/expense/{userId}");
        }
    }
}
