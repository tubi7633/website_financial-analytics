
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.HomePage
{
    public partial class MainPage
    {
        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }
        private int _id;
        protected override async Task OnInitializedAsync()
        {
            _id = await SessionStorageService.GetItemAsync<int>("userId");
        }

        private void HandleStartAnalytics()
        {
            Navigation.NavigateTo($"/transactions/{_id}");
        }
        private void HandleManualData()
        {
            Navigation.NavigateTo($"/income/{_id}");
        }
    }
}
