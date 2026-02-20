using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.MedicalInfoDTOs
{
    public class AddMedicalInfo
    {
        [Required(ErrorMessage = "Patient SSN is required")]
        public Guid PatientSSN { get; set; }

        [Required(ErrorMessage = "Doctor Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Doctor Name must be between 2 and 100 characters")]
        public string? DoctorName { get; set; }
        [Required(ErrorMessage = "Diagnosis is required")]
        [StringLength(1000, MinimumLength = 2, ErrorMessage = "Diagnosis must be between 2 and 1000 characters")]
        public string? Diagnosis { get; set; }
        [Required(ErrorMessage = "TherapyDeatils is required")]
        [StringLength(1000, MinimumLength = 2, ErrorMessage = "TherapyDeatils must be between 2 and 1000 characters")]
        public string? TherapyDeatils { get; set; }
        [Required(ErrorMessage = "Start date is required.")]
        public DateTime startDate { get; set; }
        [Required(ErrorMessage = "End date is required.")]
        public DateTime endDate { get; set; }

        [Required(ErrorMessage ="Must specify the relative")]
        public Guid RelativeSSN { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (startDate > DateTime.Today)
            {
                yield return new ValidationResult(
                    "The Start Date cannot be in the future.",
                    new[] { nameof(startDate) }
                );
            }

            if (endDate > DateTime.Today)
            {
                yield return new ValidationResult(
                    "The End Date cannot be in the future.",
                    new[] { nameof(endDate) }
                );
            }

            if (endDate <= startDate)
            {
                yield return new ValidationResult(
                    "The End Date must be strictly after the Start Date.",
                    new[] { nameof(endDate), nameof(startDate) }
                );
            }
        }
    }

}
