using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.ViewModels
{
    public class IdentityVerificationViewModel
    {
        public int UserId { get; set; }
        public IBrowserFile UploadedID { get; set; }
        public IBrowserFile Selfie { get; set; }
    }
}
