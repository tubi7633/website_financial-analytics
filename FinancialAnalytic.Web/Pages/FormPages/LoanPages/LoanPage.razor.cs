using Blazored.SessionStorage;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.FormPages.LoanPages
{
    public partial class LoanPage
    {
        [Parameter]
        public int id { get; set; }
        private int _id;
        private bool isAuthorized = false;

        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }

        [Inject]
        public ILoanService LoanService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<Loan> loans = new List<Loan>();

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

            loans = await LoanService.GetLoansByUserAsync(id) ?? new List<Loan>();
        }

        private void AddLoan()
        {
            Navigation.NavigateTo($"/loan/add/{id}");
        }

        private void EditLoan(int LoanId)
        {
            Navigation.NavigateTo($"/loan/edit/{id}/{LoanId}");
        }

        private async Task DeleteLoan(int LoanId)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this loan?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await LoanService.DeleteLoanAsync(LoanId);
                loans = await LoanService.GetLoansByUserAsync(id) ?? new List<Loan>();
                StateHasChanged();
            }
        }

        private void MoveToGoals()
        {
            Navigation.NavigateTo($"/goal/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/investment/{id}");
        }
    }
}
