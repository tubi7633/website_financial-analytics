using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.MLModels
{
    public class LoanRecoveryResult
    {
        public string Type { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal TotalInterestPaid { get; set; }
        public decimal TotalPaid { get; set; }
        public DateTime PayoffDate { get; set; }
    }

}
