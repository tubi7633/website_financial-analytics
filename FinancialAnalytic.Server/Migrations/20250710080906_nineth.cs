using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialAnalytic.Server.Migrations
{
    /// <inheritdoc />
    public partial class nineth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TransactionType",
                table: "Transactions",
                newName: "CardTransactionType");

            migrationBuilder.RenameColumn(
                name: "AccountTransaction_TransactionType",
                table: "Transactions",
                newName: "AccountTransactionType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CardTransactionType",
                table: "Transactions",
                newName: "TransactionType");

            migrationBuilder.RenameColumn(
                name: "AccountTransactionType",
                table: "Transactions",
                newName: "AccountTransaction_TransactionType");
        }
    }
}
