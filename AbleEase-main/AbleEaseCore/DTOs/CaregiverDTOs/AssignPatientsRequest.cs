using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.CaregiverDTOs
{
    public class AssignPatientsRequest
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one patient SSN is required")]
        public List<Guid> PatientSSNs { get; set; } = new List<Guid>();
    }
}
