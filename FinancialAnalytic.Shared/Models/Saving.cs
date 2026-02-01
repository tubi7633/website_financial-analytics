using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class Saving
    {
        [Key]
        public int SavingId { get; set; }

        public int UserId { get; set; }

        public string Type { get; set; }
        public decimal Amount { get; set; }

        public decimal InterestRate { get; set; }

        public DateTime StartDate { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
