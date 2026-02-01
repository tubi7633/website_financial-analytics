using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models.SideModels
{
    public class AccountType
    {
        public string Type { get; set; }

        [JsonConstructor]
        private AccountType(string type) 
        {
            Type = type;
        }

        public static readonly AccountType Dated = new("Dated");
        public static readonly AccountType Undated = new("Undated");
        public static readonly AccountType Credit = new("Credit");

        public static IEnumerable<AccountType> List() => new[] {
        Dated, Undated, Credit
    };

        public static AccountType FromCode(string type) =>
            List().FirstOrDefault(t => t.Type == type) ?? throw new ArgumentException("Invalid type");
    }
}
