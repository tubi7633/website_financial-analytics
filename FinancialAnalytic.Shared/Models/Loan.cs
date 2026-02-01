using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        public int UserId { get; set; }

        public string Type { get; set; }

        public decimal InitialAmount { get; set; }

        public decimal InterestRate { get; set; }

        public int MonthsTerm { get; set; }

        public DateTime StartDate { get; set; }

        public decimal RemainingAmount { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

    }
}
