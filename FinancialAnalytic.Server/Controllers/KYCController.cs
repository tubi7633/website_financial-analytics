using Azure.Core;
using FinancialAnalytic.Server.Data;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using FinancialAnalytic.Shared.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinancialAnalytic.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KYCController : IKYCService
    {
        private AnalyticDbContext _context;
        public KYCController(AnalyticDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddAccountAsync")]
        public async Task AddAccountAsync(Account account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        [HttpPost("AddCardAsync")]
        public async Task AddCardAsync([FromBody] Card card)
        {
            await _context.Cards.AddAsync(card);
            await _context.SaveChangesAsync();
        }

        /*
        [HttpPost("SubmitIdentity/{userId}")]
        public async Task SubmitIdentityAsync(int userId, IFormFile idFile, IFormFile selfieFile)
        {
            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", userId.ToString());
            Directory.CreateDirectory(uploadsPath);

            var idPath = Path.Combine(uploadsPath, $"{Guid.NewGuid()}_{idFile.FileName}");
            var selfiePath = Path.Combine(uploadsPath, $"{Guid.NewGuid()}_{selfieFile.FileName}");

            using (var stream = new FileStream(idPath, FileMode.Create))
                await idFile.CopyToAsync(stream);

            using (var stream = new FileStream(selfiePath, FileMode.Create))
                await selfieFile.CopyToAsync(stream);
        }
        */

        /*
        [HttpPost("SubmitIdentity/{userId}")]
        public async Task<IActionResult> SubmitIdentityAsync(int userId)
        {
            var files = Request.Form.Files;

            if (files.Count < 2)
                return BadRequest("Both ID and selfie files are required.");

            var idFile = files["idFile"];
            var selfieFile = files["selfieFile"];

            if (idFile == null || selfieFile == null)
                return BadRequest("Invalid file field names.");

            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", userId.ToString());
            Directory.CreateDirectory(uploadsPath);

            var idPath = Path.Combine(uploadsPath, $"{Guid.NewGuid()}_{idFile.FileName}");
            var selfiePath = Path.Combine(uploadsPath, $"{Guid.NewGuid()}_{selfieFile.FileName}");

            using (var stream = new FileStream(idPath, FileMode.Create))
                await idFile.CopyToAsync(stream);

            using (var stream = new FileStream(selfiePath, FileMode.Create))
                await selfieFile.CopyToAsync(stream);

            return Ok();
        }
        */


    }

}
