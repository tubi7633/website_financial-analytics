using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public DateTime DateOfBirth { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Income> Incomes { get; set; }
        public ICollection<Expense> Expenses { get; set; }
        public ICollection<Saving> Savings { get; set; }
        public ICollection<Investment> Investments { get; set; }
        public ICollection<Loan> Loans { get; set; }
        public ICollection<Goal> FinancialGoals { get; set; }
        public ICollection<Recommendation> Recommendations { get; set; }

        [ForeignKey(nameof(Account.UserId))]
        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();

        [ForeignKey(nameof(Card.UserId))]
        public ICollection<Card> Cards { get; set; } = new HashSet<Card>();

        [ForeignKey(nameof(Transaction.UserId))]
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();

        public KYCForm KYCForm { get; set; }
    }
}
