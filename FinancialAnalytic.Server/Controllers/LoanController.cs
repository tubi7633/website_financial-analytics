using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoanController : ILoanService
    {
        private AnalyticDbContext _context;
        public LoanController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost($"{nameof(AddLoanAsync)}")]
        public async Task AddLoanAsync(Loan Loan)
        {
            await _context.Loans.AddAsync(Loan);
            await _context.SaveChangesAsync();
        }

        [HttpDelete("DeleteLoanAsync/{LoanId}")]
        public async Task DeleteLoanAsync(int LoanId)
        {
            var Loan = await _context.Loans.FindAsync(LoanId);
            if (Loan == null) return;
            _context.Loans.Remove(Loan);
            await _context.SaveChangesAsync();
        }

        [HttpGet($"{nameof(GetLoanByIdAsync)}")]
        public async Task<Loan> GetLoanByIdAsync(int id)
        {
            var Loan = await _context.Loans.Where(x => x.LoanId == id).FirstOrDefaultAsync<Loan>();
            if (Loan == null) return new Loan();
            else return Loan;
        }

        [HttpGet($"{nameof(GetLoansByUserAsync)}")]
        public async Task<List<Loan>> GetLoansByUserAsync([FromQuery] int userId)
        {
            var res = await _context.Loans.Where(x => x.UserId == userId).ToListAsync();
            if (res.IsNullOrEmpty()) return new List<Loan>();
            else return res;
        }

        [HttpPut($"{nameof(UpdateLoanAsync)}")]
        public async Task UpdateLoanAsync(Loan Loan)
        {
            var affectedRows = await _context.Loans
                .Where(i => i.LoanId == Loan.LoanId)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.Type, Loan.Type)
                .SetProperty(i => i.InitialAmount, Loan.InitialAmount)
                .SetProperty(i => i.InterestRate, Loan.InterestRate)
                .SetProperty(i => i.MonthsTerm, Loan.MonthsTerm)
                .SetProperty(i => i.StartDate, Loan.StartDate)
                .SetProperty(i => i.RemainingAmount, Loan.RemainingAmount)
            );
        }
    }
}
