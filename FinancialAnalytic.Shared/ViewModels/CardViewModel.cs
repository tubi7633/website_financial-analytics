using FinancialAnalytic.Shared.Models.SideModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.ViewModels
{
    public class CardViewModel
    {
        public int UserId { get; set; }
        public CardType CardType { get; set; }
        public CardSpecification CardSpecification { get; set; }
    }
}
