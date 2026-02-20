using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class FinancialOverviewReport
    {
        public int TotalApplications { get; set; }
        public int ApprovedCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectedCount { get; set; }
        public double ApprovalRate { get; set; }
        public double PendingRate { get; set; }
        public double RejectionRate { get; set; }
        public double AverageAidPerApplication { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
