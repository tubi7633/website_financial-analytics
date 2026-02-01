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
    public class Card
    {
        [Key]
        public int CardId { get; set; }

        public int? ParentCardId { get; set; }

        public string CardType { get; set; } /*iş dünyası , gold kart,klasık kart , ogrencı dostu*/

        public string CardSpecification { get; set; } /*ek kart asıl kart */

        public int? UserId { get; set; }

        //[ForeignKey("UserId")]
        //public User User { get; set; }

        [ForeignKey(nameof(CardTransaction.CardId))]
        public ICollection<CardTransaction> Transactions { get; set; } = new List<CardTransaction>();
    }
}
