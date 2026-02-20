using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PaymentDTOs
{
    public class GetPayment
    {
        public Guid Id { get; set; }
        public DateTime date { get; set; }
        public double amount { get; set; }
        public ApprovalStatus approvalStatus { get; set; }
        public Guid? PatientSSN { get; set; }
        public Guid? FinancialId { get; set; }
        public string? PatientName { get; set; }
    }
}
