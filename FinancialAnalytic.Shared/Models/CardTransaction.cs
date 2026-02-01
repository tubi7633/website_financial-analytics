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
    //[Table(nameof(CardTransaction))]
    public class CardTransaction : Transaction
    {
        public int? CardId { get; set; }

        public string MCC { get; set; }

        public string CardTransactionType { get; set; }

        //[ForeignKey("CardId")]
        //public Card Card { get; set; }
    }
}
