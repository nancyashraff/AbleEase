using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class MedicalRecordsStatistics
    {
        public int TotalMedicalRecords { get; set; }
        public double AverageRecordsPerPatient { get; set; }
        public int RecordsAddedThisMonth { get; set; }
        public int RecordsAddedThisYear { get; set; }
        public string? MostActiveRelativeName { get; set; }
        public int MostActiveRelativeRecordCount { get; set; }
        public int MaxRecordsPerPatient { get; set; }
        public int RecordsAddedByRelatives { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
