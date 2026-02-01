using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models.SideModels
{
    public class CardSpecification
    {
        public string Specification { get; set; }

        [JsonConstructor]
        private CardSpecification(string specification)
        {
            Specification = specification;
        }

        public static readonly CardSpecification MainCard = new("Main Card");
        public static readonly CardSpecification AdditionalCard = new("Additional Card");

        public static IEnumerable<CardSpecification> List() => new[] {
            MainCard, AdditionalCard
        };

        public static CardSpecification FromCode(string specification) =>
            List().FirstOrDefault(t => t.Specification == specification) ?? throw new ArgumentException("Invalid specification");
    }
}
