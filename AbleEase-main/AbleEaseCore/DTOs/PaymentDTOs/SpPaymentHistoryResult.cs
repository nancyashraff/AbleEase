using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PaymentDTOs
{
    public class SpPaymentHistoryResult
    {
        public Guid Id { get; set; }
        public DateTime date { get; set; }
        public double amount { get; set; }
        public string approvalStatus { get; set; } = string.Empty;
        public Guid? PatientSSN { get; set; }
        public Guid? FinancialId { get; set; }
        public string? PatientName { get; set; }
    }
}
