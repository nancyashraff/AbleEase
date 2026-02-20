using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PaymentDTOs
{
    public class AddPayment
    {
        [Required(ErrorMessage ="Amount is Rquired")]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be positive.")]
        public double amount { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
        [Required(ErrorMessage = "Must Specify the associated patient")]
        public Guid PatientSSN { get; set; }
        public Guid? FinancialId { get; set; }
    }
}
