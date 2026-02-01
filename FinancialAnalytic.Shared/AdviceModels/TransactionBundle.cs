using FinancialAnalytic.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.AdviceModels
{
    public class TransactionBundle
    {
        public List<AccountTransaction> AccountTransactions { get; set; }
        public List<CardTransaction> CardTransactions { get; set; }
    }

}
