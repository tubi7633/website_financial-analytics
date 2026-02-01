using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Server.MLModels;
using FinancialAnalytic.Shared.AdviceModels;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Models.SideModels;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserProfileController : IUserProfileService
    {
        private AnalyticDbContext _context;
        public UserProfileController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost("GetRatios")]
        public Task<Dictionary<string, double>> GetRatios([FromBody] TransactionBundle input)
        {
            double entertainmentAmount = 0;
            double foodAmount = 0;
            double subscriptionAmount = 0;
            double transportationAmount = 0;
            double shoppingAmount = 0;
            double healthcareAmount = 0;
            double utilitiesAmount = 0;
            double educationAmount = 0;
            double travelAmount = 0;
            double deptAmount = 0;
            double insuranceAmount = 0;
            double autoAmount = 0;
            double personalcareAmount = 0;
            double charityAmount = 0;
            double otherAmount = 0;
            double totalAmount = 0;

            var engine = new TransactionCategorizer();

            foreach (var transaction in input.AccountTransactions)
            {
                if (transaction.IsCredit) continue;

                var category = engine.PredictCategory(transaction.AccountTransactionType);
                var amount = (double)transaction.Amount;
                totalAmount += (double)amount;
                
                if (category == "Entertainment") entertainmentAmount += amount;
                else if (category == "Food") foodAmount += amount;
                else if (category == "Subscription") subscriptionAmount += amount;
                else if (category == "Transportation") transportationAmount += amount;
                else if (category == "Shopping") shoppingAmount += amount;
                else if (category == "Healthcare") healthcareAmount += amount;
                else if (category == "Utilities") utilitiesAmount += amount;
                else if (category == "Education") educationAmount += amount;
                else if (category == "Travel") travelAmount += amount;
                else if (category == "Dept") deptAmount += amount;
                else if (category == "Insurance") insuranceAmount += amount;
                else if (category == "Auto") autoAmount += amount;
                else if (category == "PersonalCare") personalcareAmount += amount;
                else if (category == "Charity") charityAmount += amount;
                else if (category == "Other") otherAmount += amount;
                
            }
            foreach (var transaction in input.CardTransactions)
            {
                if (transaction.IsCredit) continue;

                var category = engine.PredictCategory(MCCCode.FromCode(transaction.MCC).Name);
                var amount = (double)transaction.Amount;
                totalAmount += (double)amount;

                if (category == "Entertainment") entertainmentAmount += amount;
                else if (category == "Food") foodAmount += amount;
                else if (category == "Subscription") subscriptionAmount += amount;
                else if (category == "Transportation") transportationAmount += amount;
                else if (category == "Shopping") shoppingAmount += amount;
                else if (category == "Healthcare") healthcareAmount += amount;
                else if (category == "Utilities") utilitiesAmount += amount;
                else if (category == "Education") educationAmount += amount;
                else if (category == "Travel") travelAmount += amount;
                else if (category == "Dept") deptAmount += amount;
                else if (category == "Insurance") insuranceAmount += amount;
                else if (category == "Auto") autoAmount += amount;
                else if (category == "PersonalCare") personalcareAmount += amount;
                else if (category == "Charity") charityAmount += amount;
                else if (category == "Other") otherAmount += amount;
            }

            return Task.FromResult(new Dictionary<string, double>
            {
                ["EntertainmentRatio"] = entertainmentAmount / totalAmount,
                ["FoodRatio"] = foodAmount / totalAmount,
                ["SubscriptionRatio"] = subscriptionAmount / totalAmount,
                ["TransportationRatio"] = transportationAmount / totalAmount,
                ["ShoppingRatio"] = shoppingAmount / totalAmount,
                ["HealthcareRatio"] = healthcareAmount / totalAmount,
                ["UtilitiesRatio"] = utilitiesAmount / totalAmount,
                ["EducationRatio"] = educationAmount / totalAmount,
                ["TravelRatio"] = travelAmount / totalAmount,
                ["DebtRatio"] = deptAmount / totalAmount,
                ["InsuranceRatio"] = insuranceAmount / totalAmount,
                ["AutoRatio"] = autoAmount / totalAmount,
                ["PersonalCareRatio"] = personalcareAmount / totalAmount,
                ["CharityRatio"] = charityAmount / totalAmount,
                ["OtherRatio"] = otherAmount / totalAmount
            });
        }
    }
}


