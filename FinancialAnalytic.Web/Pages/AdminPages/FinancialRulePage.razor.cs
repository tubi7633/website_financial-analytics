using Blazored.SessionStorage;
using FinancialAnalytic.Client.Services;
using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.AdminPages
{
    public partial class FinancialRulePage
    {
        [Inject] public IAdviceEngineService AdviceEngineService { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        private List<FinancialRule> rules = new List<FinancialRule>();

        protected async override Task OnInitializedAsync()
        {
            rules = await AdviceEngineService.GetAllRules() ?? new List<FinancialRule>();
        }

        private void AddRule()
        {
            Navigation.NavigateTo($"/admin/addrule");
        }

        private void EditRule(int id)
        {
            Navigation.NavigateTo($"/admin/editrule/{id}");
        }

        private async Task DeleteRule(int id)
        {
            bool? result = await DialogService.ShowMessageBox(
                "Confirm Delete",
                "Are you sure you want to delete this rule?",
                yesText: "Yes", noText: "Cancel"
                );

            if (result == true)
            {
                await AdviceEngineService.DeleteFinancialRule(id);
                rules = await AdviceEngineService.GetAllRules() ?? new List<FinancialRule>();
                StateHasChanged();
            }
        }
    }
}
