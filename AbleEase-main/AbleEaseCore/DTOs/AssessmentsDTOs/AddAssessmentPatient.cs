using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AssessmentsDTOs
{
    public class AddAssessmentPatient
    {
        [Required(ErrorMessage ="PatientSSN is required")]
        public Guid PatientSSN { get; set; }
        [Required(ErrorMessage = "OrganizationSSN is required")]
        public Guid AssessmentProgramOrganizationSSN { get; set; }
        [Required(ErrorMessage = "ProgramId is required")]
        public int AssessmentProgramId { get; set; }
        [Required(ErrorMessage = "AssessmentId is required")]
        public int AssessmentId { get; set; }

        [Required(ErrorMessage = "Grade is required.")]
        [Range(0.0, 100.0, ErrorMessage = "Grade must be between 0 and 100.")]
        public double Grade { get; set; }

        [Required(ErrorMessage = "Assessment date is required.")]
       
        public DateTime AssessmentDate { get; set; }
    }
}
