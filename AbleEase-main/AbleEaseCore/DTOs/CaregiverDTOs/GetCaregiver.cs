using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.CaregiverDTOs
{
    public class GetCaregiver
    {
        public Guid SSN { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactInfo { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }

        // Related Organization
        public Guid? OrganizationSSN { get; set; }
        public string? OrganizationName { get; set; }

        public string? ImageUrl { get; set; }

    

        public string? Experience { get; set; }

        // Statistics
        public int TotalPatients { get; set; }
        public int TotalReports { get; set; }

        // Optional: Include collections
        public List<PatientSummaryDTO>? Patients { get; set; }
        public List<ReportSummaryDTO>? Reports { get; set; }

    }
    public class PatientSummaryDTO
    {
        public Guid SSN { get; set; }
        public string Name { get; set; } = string.Empty;
        public Gender Gender { get; set; }
    }

    public class ReportSummaryDTO
    {
        public Guid Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public Guid? PatientSSN { get; set; }
        public string? PatientName { get; set; }
    }
}
