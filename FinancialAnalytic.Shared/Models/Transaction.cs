using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    //[Table(nameof(Transaction))]
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        public bool IsCredit { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; }

        public DateTime TransactionDate { get; set; }
        public int? UserId { get; set; }

        //[ForeignKey("UserId")]
        //public User User { get; set; }
    }
}
