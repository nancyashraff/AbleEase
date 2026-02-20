using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AssessmentsDTOs
{
    public class UpdateAssessmentPatient
    {
        [Range(0.0, 100.0, ErrorMessage = "Grade must be between 0 and 100.")]
        public double? Grade { get; set; }
        public DateTime? AssessmentDate { get; set; }
    }
}
