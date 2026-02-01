using FinancialAnalytic.Shared.Models.SideModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.ViewModels
{
    public class AccountViewModel
    {
        public int UserId { get; set; }
        public AccountType AccountType { get; set; }
    }
}
