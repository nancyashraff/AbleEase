using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class PatientStatisticsDashboard
    {
        public int TotalPatients { get; set; }
        public double AverageAge { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public double MalePercentage { get; set; }
        public double FemalePercentage { get; set; }
        public int PatientsInPrograms { get; set; }
        public double ProgramEnrollmentRate { get; set; }
    }
}
