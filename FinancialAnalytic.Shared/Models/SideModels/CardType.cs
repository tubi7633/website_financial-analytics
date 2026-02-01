using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models.SideModels
{
    public class CardType
    {
        public string Type { get; set; }

        [JsonConstructor]
        private CardType(string type) 
        { 
            Type = type;
        }

        public static readonly CardType JobWorld = new("Job World");
        public static readonly CardType GoldCard = new("Gold Card");
        public static readonly CardType ClassicCard = new("Classic Card");
        public static readonly CardType StudentCard = new("Student Card");

        public static IEnumerable<CardType> List() => new[] {
            JobWorld, GoldCard, ClassicCard, StudentCard
        };

        public static CardType FromCode(string type) =>
        List().FirstOrDefault(t => t.Type == type) ?? throw new ArgumentException("Invalid type");
    }
}
