using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.ViewModels;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Services
{
    public interface IKYCService
    {
        public Task AddCardAsync(Card card);
        public Task AddAccountAsync(Account account);
        //public Task SubmitIdentityAsync(IdentityVerificationViewModel model);
    }
}
