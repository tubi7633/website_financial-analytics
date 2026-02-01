using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.GoalPages
{
    public partial class GoalAddPage
    {
        [Parameter]
        public int id { get; set; }

        private Goal goal = new();

        [Inject]
        public IGoalService GoalService { get; set; }

        protected override void OnInitialized()
        {
            goal.UserId = id;
        }

        private async Task HandleValidSubmit()
        {
            await GoalService.AddGoalAsync(goal);
            Navigation.NavigateTo($"/goal/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/goal/{id}");
        }
    }
}
