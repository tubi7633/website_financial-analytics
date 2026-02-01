using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models
{
    public class KYCForm
    {
        [Key]
        public int KYCFormId { get; set; }

        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        public bool IsCardInfoCompleted { get; set; } = false;
        public bool IsAccountInfoCompleted { get; set; } = false;
        public bool IsIdentityVerificationCompleted { get; set; } = false;

        public KYCStatus Status { get; set; } = KYCStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedAt { get; set; }
    }

    public enum KYCStatus
    {
        Pending,
        Approved,
        Rejected
    }

}
