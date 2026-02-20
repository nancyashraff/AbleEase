using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.DetailedReportDTOs
{
    public class PatientProgramEnrollmentReport
    {
        public List<PatientProgramEnrollmentRow> Rows { get; set; } = new();
        public PatientProgramEnrollmentSummary Summary { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
    }
    public class PatientProgramEnrollmentRow
    {
        public string ProgramName { get; set; } = string.Empty;
        public Guid ProgramOrganizationSSN { get; set; }
        public int ProgramId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public Guid PatientSSN { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? CaregiverName { get; set; }
    }

    public class PatientProgramEnrollmentSummary
    {
        public int TotalPrograms { get; set; }
        public int TotalEnrollments { get; set; }
    }
}
