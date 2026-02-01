using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class Investment
    {
        [Key]
        public int InvestmentId { get; set; }

        public int UserId { get; set; }

        public string Type { get; set; }

        public decimal Amount { get; set; }

        public DateTime InvestmentDate { get; set; }

        public decimal CurrentValue { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
