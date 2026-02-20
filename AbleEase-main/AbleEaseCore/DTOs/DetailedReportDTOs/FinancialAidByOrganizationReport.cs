using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.DetailedReportDTOs
{
    public class FinancialAidByOrganizationReport
    {
        public List<FinancialAidByOrganizationRow> Rows { get; set; } = new();
        public FinancialAidByOrganizationSummary Summary { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
    }

    public class FinancialAidByOrganizationRow
    {
        public string OrganizationName { get; set; } = string.Empty;
        public Guid OrganizationSSN { get; set; }
        public ApprovalStatus Status { get; set; }
        public int ApplicationCount { get; set; }
        public double Percentage { get; set; }
    }

    public class FinancialAidByOrganizationSummary
    {
        public int TotalOrganizations { get; set; }
        public int TotalApplications { get; set; }
        public double OverallApprovalRate { get; set; }
    }
}
