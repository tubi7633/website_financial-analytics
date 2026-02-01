using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class Goal
    {
        [Key]
        public int GoalId { get; set; }

        public int UserId { get; set; }

        public string GoalName { get; set; }

        public decimal TargetAmount { get; set; }

        public DateTime TargetDate { get; set; }

        public decimal Balance { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
