using FinancialAnalytic.Shared.MLModels;
using FinancialAnalytic.Shared.Models;

namespace FinancialAnalytic.Server.Services
{
    public static class LoanRecoveryCalculator
    {
        public static LoanRecoveryResult CalculateRecovery(Loan loan)
        {
            var monthlyRate = (double)loan.InterestRate;
            var totalMonths = loan.MonthsTerm;

            var monthlyPayment = loan.InitialAmount * (decimal)(
                (monthlyRate * Math.Pow((1 + monthlyRate), totalMonths)) /
                (Math.Pow(1 + monthlyRate, totalMonths) - 1)
            );

            var totalPaid = monthlyPayment * totalMonths;
            var totalInterest = totalPaid - loan.InitialAmount;

            return new LoanRecoveryResult
            {
                Type = loan.Type,
                MonthlyPayment = Math.Round(monthlyPayment, 2),
                TotalPaid = Math.Round(totalPaid, 2),
                TotalInterestPaid = Math.Round(totalInterest, 2),
                PayoffDate = loan.StartDate.AddMonths(totalMonths)
            };
        }
    }

}
