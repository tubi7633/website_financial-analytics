using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.AdminPages
{
    public partial class FinancialRuleEditPage
    {
        [Parameter] public int id { get; set; }

        [Inject] public IAdviceEngineService AdviceEngineService { get; set; }
        [Inject] public NavigationManager Navigation { get; set; }

        private FinancialRule rule;

        protected override async Task OnInitializedAsync()
        {
            rule = await AdviceEngineService.GetFinancialRuleById(id);
        }

        private async Task UpdateRule()
        {
            await AdviceEngineService.UpdateFinancialRule(rule!);
            Navigation.NavigateTo("/admin/financial-rules");
        }

        private void GoBack()
        {
            Navigation.NavigateTo("/admin/financial-rules");
        }
    }
}
