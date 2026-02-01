using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models.SideModels
{
    public class TransactionType
    {
        public string Code { get; private set; }
        public string Description { get; private set; }

        [JsonConstructor]
        private TransactionType(string code, string description)
        {
            Code = code;
            Description = description;
        }

        public static readonly TransactionType Deposit = new("DEP", "Deposit");
        public static readonly TransactionType Withdrawal = new("WD", "Withdrawal");
        public static readonly TransactionType Transfer = new("TRF", "Transfer");
        public static readonly TransactionType Purchase = new("PUR", "Purchase");
        public static readonly TransactionType Refund = new("RF", "Refund");
        public static readonly TransactionType Payment = new("PMT", "Payment");

        public static IEnumerable<TransactionType> List() => new[] {
        Deposit, Withdrawal, Transfer, Purchase, Refund, Payment
    };

        public static TransactionType FromCode(string code) =>
            List().FirstOrDefault(t => t.Code == code) ?? throw new ArgumentException("Invalid code");
    }

}
