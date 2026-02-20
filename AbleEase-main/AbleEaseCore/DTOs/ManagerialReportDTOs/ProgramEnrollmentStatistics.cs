using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class ProgramEnrollmentStatistics
    {
        public int TotalPrograms { get; set; }
        public int ActivePrograms { get; set; }
        public int InactivePrograms { get; set; }
        public int TotalEnrolledPatients { get; set; }
        public double AveragePatientsPerProgram { get; set; }
        public string? MostPopularProgramName { get; set; }
        public int MostPopularProgramPatientCount { get; set; }
        public string? LeastPopularProgramName { get; set; }
        public int LeastPopularProgramPatientCount { get; set; }
        public int ProgramsWithNoPatients { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
