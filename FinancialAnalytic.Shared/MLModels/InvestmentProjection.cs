using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.MLModels
{
    public class InvestmentProjection
    {
        public string InvestmentType { get; set; }
        public float OriginalAmount { get; set; }
        public float ProjectedAmount { get; set; }
        public float GrowthRate { get; set; }
        public string RiskLevel { get; set; }
    }

}
