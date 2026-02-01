using Blazored.SessionStorage;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.FormPages.InvestmentPages
{
    public partial class InvestmentPage
    {
        [Parameter]
        public int id { get; set; }
        private int _id;
        private bool isAuthorized = false;

        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }

        [Inject]
        public IInvestmentService InvestmentService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<Investment> investments = new List<Investment>();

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

            investments = await InvestmentService.GetInvestmentsByUserAsync(id) ?? new List<Investment>();
        }

        private void AddInvestment()
        {
            Navigation.NavigateTo($"/investment/add/{id}");
        }

        private void EditInvestment(int InvestmentId)
        {
            Navigation.NavigateTo($"/investment/edit/{id}/{InvestmentId}");
        }

        private async Task DeleteInvestment(int InvestmentId)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this investment?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await InvestmentService.DeleteInvestmentAsync(InvestmentId);
                investments = await InvestmentService.GetInvestmentsByUserAsync(id) ?? new List<Investment>();
                StateHasChanged();
            }
        }
        private void MoveToLoans()
        {
            Navigation.NavigateTo($"/loan/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/saving/{id}");
        }
    }
}
