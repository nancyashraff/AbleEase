using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AssessmentsDTOs
{
    public class GetAssessmentPatient
    {
        public Guid PatientSSN { get; set; }
        public Guid AssessmentProgramOrganizationSSN { get; set; }
        public int AssessmentProgramId { get; set; }
        public int AssessmentId { get; set; }
        public double Grade { get; set; }
        public DateTime AssessmentDate { get; set; }
    }
}
