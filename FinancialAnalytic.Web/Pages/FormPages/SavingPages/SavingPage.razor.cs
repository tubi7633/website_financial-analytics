using Blazored.SessionStorage;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.FormPages.SavingPages
{
    public partial class SavingPage
    {
        [Parameter]
        public int id { get; set; }
        private int _id;
        private bool isAuthorized = false;

        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }

        [Inject]
        public ISavingService SavingService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<Saving> savings = new List<Saving>();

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

            savings = await SavingService.GetSavingsByUserAsync(id) ?? new List<Saving>();
        }

        private void AddSaving()
        {
            Navigation.NavigateTo($"/saving/add/{id}");
        }

        private void EditSaving(int savingId)
        {
            Navigation.NavigateTo($"/saving/edit/{id}/{savingId}");
        }

        private async Task DeleteSaving(int savingId)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this saving?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await SavingService.DeleteSavingAsync(savingId);
                savings = await SavingService.GetSavingsByUserAsync(id) ?? new List<Saving>();
                StateHasChanged();
            }
        }

        private void MoveToInvestments()
        {
            Navigation.NavigateTo($"/investment/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/expense/{id}");
        }
    }
}
