using Blazored.SessionStorage;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.FormPages.GoalPages
{
    public partial class GoalPage
    {
        [Parameter]
        public int id { get; set; }
        private int _id;
        private bool isAuthorized = false;
        private bool showAlert = false;

        [Inject]
        public ISessionStorageService SessionStorageService { get; set; }

        [Inject]
        public IGoalService GoalService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<Goal> goals = new List<Goal>();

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

            goals = await GoalService.GetGoalsByUserAsync(id) ?? new List<Goal>();
        }

        private void AddGoal()
        {
            Navigation.NavigateTo($"/goal/add/{id}");
        }

        private void EditGoal(int GoalId)
        {
            Navigation.NavigateTo($"/goal/edit/{id}/{GoalId}");
        }

        private async Task DeleteGoal(int GoalId)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this goal?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await GoalService.DeleteGoalAsync(GoalId);
                goals = await GoalService.GetGoalsByUserAsync(id) ?? new List<Goal>();
                StateHasChanged();
            }
        }

        private async Task MoveToRecommendations()
        {
            if (goals.Count == 0)
            {
                showAlert = true;
                await Task.Delay(3000);
                showAlert = false;
                StateHasChanged();
            }
            else Navigation.NavigateTo($"/recommendation/{id}");
        }

        private void GoBack()
        {
            Navigation.NavigateTo($"/loan/{id}");
        }
    }
}
