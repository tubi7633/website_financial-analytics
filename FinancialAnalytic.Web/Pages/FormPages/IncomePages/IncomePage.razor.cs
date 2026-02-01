using Blazored.SessionStorage;
using FinancialAnalytic.Client.Services;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.FormPages.IncomePages
{
    public partial class IncomePage
    {
        [Parameter]
        public int id { get; set; }
        private int _id;
        private bool isAuthorized = false;
        private bool showAlert = false;

        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }

        [Inject]
        public IIncomeService IncomeService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<Income> incomes = new List<Income>();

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

            incomes = await IncomeService.GetIncomesByUserAsync(id) ?? new List<Income>();
        }

        private void AddIncome()
        {
            Navigation.NavigateTo($"/income/add/{id}");
        }

        private void EditIncome(int incomeId)
        {
            Navigation.NavigateTo($"/income/edit/{id}/{incomeId}");
        }

        private async Task DeleteIncome(int incomeId)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this income?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await IncomeService.DeleteIncomeAsync(incomeId);
                incomes = await IncomeService.GetIncomesByUserAsync(id) ?? new List<Income>();
                StateHasChanged();
            }
        }

        private async Task MoveToExpenses()
        {
            if (incomes.Count == 0)
            {
                showAlert = true;
                await Task.Delay(3000);
                showAlert = false;
                StateHasChanged();
            }
            else Navigation.NavigateTo($"/expense/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo("/home");
        }
    }
}
