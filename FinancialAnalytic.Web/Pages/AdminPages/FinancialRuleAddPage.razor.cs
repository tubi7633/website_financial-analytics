using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace FinancialAnalytic.Web.Pages.AdminPages
{
    public partial class FinancialRuleAddPage
    {

        private FinancialRule rule = new();

        [Inject] public IAdviceEngineService AdviceEngineService { get; set; }

        private async Task HandleValidSubmit()
        {
            await AdviceEngineService.AddFinancialRule(rule);
            Navigation.NavigateTo("/admin/financial-rules");
        }

        private void GoBack()
        {
            Navigation.NavigateTo("/admin/financial-rules");
        }
    }
}
