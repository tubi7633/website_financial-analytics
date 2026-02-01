using FinancialAnalytic.Shared.Models.SideModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        public string AccountType { get; set; } /*Vadeli vadesiz kredi */

        public int? UserId { get; set; }

        //[ForeignKey("UserId")]
        //public User User { get; set; }
        [ForeignKey(nameof(AccountTransaction.AccountId))]
        public ICollection<AccountTransaction> Transactions { get; set; } = new List<AccountTransaction>();
    }
}
