using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PaymentDTOs
{
    public class UpdatePayment
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive.")]
        public double? Amount { get; set; }
        public ApprovalStatus? ApprovalStatus { get; set; }
    }
}
