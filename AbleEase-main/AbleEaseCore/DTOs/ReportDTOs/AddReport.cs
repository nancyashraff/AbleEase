using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ReportDTOs
{
    public class AddReport
    {
        [Required(ErrorMessage = "Subject is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Subject must be between 5 and 200 characters")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required")]
        [StringLength(5000, MinimumLength = 10, ErrorMessage = "Content must be between 10 and 5000 characters")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Patient SSN is required")]
        public Guid PatientSSN { get; set; }

        [Required(ErrorMessage = "Program Organization SSN is required")]
        public Guid ProgramOrganizationSSN { get; set; }

        [Required(ErrorMessage = "Program ID is required")]
        public int ProgramId { get; set; }

        // Note: CaregiverSSN will be set automatically based on the patient's caregiver
    }
}
