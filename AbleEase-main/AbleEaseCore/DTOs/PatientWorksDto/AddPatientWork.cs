using AbleEaseCore.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PatientWorksDto
{
    public class AddPatientWork
    {
        [Required(ErrorMessage = "PatientSSN is required")]

        public Guid PatientSSN { get; set; }

        [Required(ErrorMessage = "OrganizationSSN is required")]

        public Guid OrganizationSSN { get; set; }

        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]

        public string? JobTitle { get; set; }

        [Required(ErrorMessage = "Salary is required")]

        public double Salary { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        [BirthDateValidation(ErrorMessage = "Cannot be date in the future")]

        public DateTime StartDate { get; set; }
    }

}
