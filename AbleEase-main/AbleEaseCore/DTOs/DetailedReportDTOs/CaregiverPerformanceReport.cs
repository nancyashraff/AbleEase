using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.DetailedReportDTOs
{
    public class CaregiverPerformanceReport
    {
        public List<CaregiverPerformanceRow> Rows { get; set; } = new();
        public CaregiverPerformanceSummary Summary { get; set; } = new();
    }

    public class CaregiverPerformanceRow
    {
        public string OrganizationName { get; set; } = string.Empty;
        public Guid CaregiverSSN { get; set; }
        public string CaregiverName { get; set; } = string.Empty;
        public int PatientCount { get; set; }
        public int ReportCount { get; set; }
        public double AverageReportsPerMonth { get; set; }
    }

    public class CaregiverPerformanceSummary
    {
        public int TotalOrganizations { get; set; }
        public int TotalCaregivers { get; set; }
        public int TotalPatients { get; set; }
        public int TotalReports { get; set; }
    }
}
