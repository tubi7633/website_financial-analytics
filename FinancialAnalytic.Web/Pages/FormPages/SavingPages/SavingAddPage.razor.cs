using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.SavingPages
{
    public partial class SavingAddPage
    {
        [Parameter]
        public int id { get; set; }

        private Saving saving = new();

        [Inject]
        public ISavingService SavingService { get; set; }

        protected override void OnInitialized()
        {
            saving.UserId = id;
        }

        private async Task HandleValidSubmit()
        {
            await SavingService.AddSavingAsync(saving);
            Navigation.NavigateTo($"/saving/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/saving/{id}");
        }
    }
}
