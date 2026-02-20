using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class ReportGenerationStatistics
    {
        public int TotalReports { get; set; }
        public int ReportsThisMonth { get; set; }
        public int ReportsThisQuarter { get; set; }
        public int ReportsThisYear { get; set; }
        public double AverageReportsPerCaregiver { get; set; }
        public string? MostActiveCaregiverName { get; set; }
        public int MostActiveCaregiverReportCount { get; set; }
        public int LeastReportsGenerated { get; set; }
        public double AverageReportsPerPatient { get; set; }
        public int CaregiversWithNoReports { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
