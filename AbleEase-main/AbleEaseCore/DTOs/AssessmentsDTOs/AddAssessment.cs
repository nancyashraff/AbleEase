using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AssessmentsDTOs
{
    public class AddAssessment
    {
        [Required(ErrorMessage ="OrganizationSSN is required")]
        public Guid ProgramOrganizationSSN { get; set; }
        [Required(ErrorMessage = "ProgramId is required")]
        public int ProgramId { get; set; }

        [Required(ErrorMessage = "Assessment title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; }
    }
}
