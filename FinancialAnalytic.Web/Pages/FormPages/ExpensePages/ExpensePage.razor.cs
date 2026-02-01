using Blazored.SessionStorage;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.FormPages.ExpensePages
{
    public partial class ExpensePage
    {
        [Parameter]
        public int id { get; set; }
        private int _id;
        private bool isAuthorized = false;
        private bool showAlert = false;

        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }

        [Inject]
        public IExpenseService ExpenseService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<Expense> expenses = new List<Expense>();

        protected override async Task OnInitializedAsync()
        {
            _id = await SessionStorageService.GetItemAsync<int>("userId");

            if (_id != id || _id == 0)
            {
                Navigation.NavigateTo("/login", forceLoad: true);
            }
            else
            {
                isAuthorized = true;
            }

            expenses = await ExpenseService.GetExpensesByUserAsync(id) ?? new List<Expense>();
        }

        private void AddExpense()
        {
            Navigation.NavigateTo($"/expense/add/{id}");
        }

        private void EditExpense(int expenseId)
        {
            Navigation.NavigateTo($"/expense/edit/{id}/{expenseId}");
        }

        private async Task DeleteExpense(int expenseId)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this expense?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await ExpenseService.DeleteExpenseAsync(expenseId);
                expenses = await ExpenseService.GetExpensesByUserAsync(id) ?? new List<Expense>();
                StateHasChanged();
            }
        }

        private async Task MoveToSavings()
        {
            if (expenses.Count == 0)
            {
                showAlert = true;
                await Task.Delay(3000);
                showAlert = false;
                StateHasChanged();
            }
            else Navigation.NavigateTo($"/saving/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/income/{id}");
        }
    }
}
