using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.SavingPages
{
    public partial class SavingEditPage
    {
        [Parameter] public int userId { get; set; }
        [Parameter] public int savingId { get; set; }

        [Inject] public ISavingService SavingService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private Saving? saving;

        protected override async Task OnInitializedAsync()
        {
            saving = await SavingService.GetSavingByIdAsync(savingId);
        }

        private async Task UpdateSaving()
        {
            await SavingService.UpdateSavingAsync(saving!);
            Navigation.NavigateTo($"/saving/{userId}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/saving/{userId}");
        }
    }
}
