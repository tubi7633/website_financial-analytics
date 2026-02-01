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
    //[Table(nameof(AccountTransaction))]

    public class AccountTransaction : Transaction
    {
        public int? AccountId { get; set; }

        public string AccountTransactionType { get; set; }
        /*public string? TransactionType { get; set; } EOSI (ıban ıle), EOSU (uban), EOSC (kart ıle ) ,KurumOdeme, TRANS(banka ıcı havale),Kart Harcaması (CARDTT),Kart ödeme(Kartt)*/

        //[ForeignKey("AccountId")]
        //public Account Account { get; set; }
    }
}
