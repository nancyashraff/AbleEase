using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbleEaseCore.DTOs.PatientDTOs
{
    public class GetPatient
    {
        public Guid SSN { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? ContactInfo { get; set; }
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public Guid? RelativeSSN { get; set; }
        public string? RelativeName { get; set; }
        public Guid? CaregiverSSN { get; set; }
        public string? CaregiverName { get; set; }
        public Guid? ProgramOrganizationSSN { get; set; }
        public int? ProgramId { get; set; }
        public string? ProgramName { get; set; }
    }
}
