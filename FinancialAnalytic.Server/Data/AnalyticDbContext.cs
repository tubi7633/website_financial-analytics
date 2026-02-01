using Microsoft.EntityFrameworkCore;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.AdviceModels;

namespace FinancialAnalytic.Server.Data
{
    public class AnalyticDbContext : DbContext
    {
        public AnalyticDbContext(DbContextOptions<AnalyticDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Saving> Savings { get; set; }
        public DbSet<Investment> Investments { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AccountTransaction> AccountTransactions { get; set; }
        public DbSet<CardTransaction> CardTransactions { get; set; }
        public DbSet<KYCForm> KYCForms { get; set; }

        public DbSet<FinancialRule> FinancialRules { get; set; }

    }
}
