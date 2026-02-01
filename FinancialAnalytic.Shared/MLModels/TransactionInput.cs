using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.MLModels
{
    public class TransactionInput
    {
        [ColumnName("TransactionType")]
        public string TransactionType { get; set; }

        [ColumnName("Amount")]
        public float Amount { get; set; }

        [ColumnName("Category")]
        public string Category { get; set; }

        [ColumnName("RecommendedAction")]
        public string RecommendedAction { get; set; }
    }
}
