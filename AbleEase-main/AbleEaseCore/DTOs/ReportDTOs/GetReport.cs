using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ReportDTOs
{
    public class GetReport
    {
        public Guid Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        // Patient info
        public Guid? PatientSSN { get; set; }
        public string? PatientName { get; set; }

        // Caregiver info
        public Guid? CaregiverSSN { get; set; }
        public string? CaregiverName { get; set; }

        // Program info
        public Guid? ProgramOrganizationSSN { get; set; }
        public int? ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public string? OrganizationName { get; set; }
    }
}
