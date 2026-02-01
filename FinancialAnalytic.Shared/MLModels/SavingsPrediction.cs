using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.ML.Data;

namespace FinancialAnalytic.Shared.MLModels
{
    public class SavingsPrediction
    {
        [ColumnName("Score")]
        public float PredictedSavings { get; set; }
    }
}
