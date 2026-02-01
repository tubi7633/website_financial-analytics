using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MLAnalyticsApp.TransactionAdviceAnalytics
{
    public class TransactionData
    {
        [LoadColumn(0)]
        public string Category { get; set; }
        [LoadColumn(1)]
        public string Type { get; set; }
    }

    public class TransactionPrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedCategory { get; set; }
    }

}
