using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.AdviceModels
{
    public class FinancialRule
    {
        [Key]
        public int Id { get; set; }
        public string Feature { get; set; }
        public double Threshold { get; set; }
        public string Comparison { get; set; } // "<", ">", "=="
        public string Advice { get; set; }
    }
}
