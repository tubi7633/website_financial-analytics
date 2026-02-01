using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.FormPages.GoalPages
{
    public partial class GoalEditPage
    {
        [Parameter] public int userId { get; set; }
        [Parameter] public int goalId { get; set; }

        [Inject] public IGoalService GoalService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private Goal? goal;

        protected override async Task OnInitializedAsync()
        {
            goal = await GoalService.GetGoalByIdAsync(goalId);
        }

        private async Task UpdateGoal()
        {
            await GoalService.UpdateGoalAsync(goal!);
            Navigation.NavigateTo($"/goal/{userId}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/goal/{userId}");
        }
    }
}
