using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AssessmentsDTOs
{
    public class GetAssessment
    {
        public Guid ProgramOrganizationSSN { get; set; }
        public int ProgramId { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
