using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class PaymentStatistics
    {
        public int TotalPaymentsAllTime { get; set; }
        public int PaymentsThisMonth { get; set; }
        public int PaymentsThisYear { get; set; }
        public double TotalAmountAllTime { get; set; }
        public double TotalAmountThisMonth { get; set; }
        public double TotalAmountThisYear { get; set; }
        public double AveragePaymentAmount { get; set; }
        public double LargestPayment { get; set; }
        public double SmallestPayment { get; set; }
        public int ApprovedPayments { get; set; }
        public int PendingPayments { get; set; }
        public int RejectedPayments { get; set; }
        public double ApprovalRate { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
