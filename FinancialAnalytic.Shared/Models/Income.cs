using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class Income
    {
        [Key]
        public int IncomeId { get; set; }

        public int UserId { get; set; }

        public string Source { get; set; }

        public decimal Amount { get; set; }

        public DateTime ReceivedAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
