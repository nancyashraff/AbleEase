using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class CaregiverWorkloadStatistics
    {
        public int TotalCaregivers { get; set; }
        public double AveragePatientsPerCaregiver { get; set; }
        public int MaxPatientsPerCaregiver { get; set; }
        public int MinPatientsPerCaregiver { get; set; }
        public string? MostLoadedCaregiverName { get; set; }
        public int CaregiversWithZeroPatients { get; set; }
        public int TotalReportsGenerated { get; set; }
        public double AverageReportsPerCaregiver { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
