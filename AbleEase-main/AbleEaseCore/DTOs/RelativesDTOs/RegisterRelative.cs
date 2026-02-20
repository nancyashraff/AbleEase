using AbleEaseCore.Validations;
using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.RelativesDTOs
{
    public class RegisterRelative
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Address is required")]
        [StringLength(250, MinimumLength = 4, ErrorMessage = "Address must be between 4 and 250 characters")]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Contact information is required")]
        [StringLength(50, ErrorMessage = "Contact info cannot exceed 50 characters")]
        [Phone(ErrorMessage = "Please provide a valid phone number")]
        public string? ContactInfo { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender value")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Birth date is required")]
        [DataType(DataType.Date)]
        [BirthDateValidation(ErrorMessage = "Birth date must be valid")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "PatientSSN is required")]
        public Guid PatientSSN { get; set; }




        

      
        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Please enter a valid format for email address")]

        public string? Email { get; set; }

        [Required(ErrorMessage = "Please enter a password")]

        public string? Password { get; set; }

        [Required(ErrorMessage = "Please enter confirm password")]
        [Compare("Password", ErrorMessage = "Confirm password must be similar to password")]



        public string? ConfirmPassword { get; set; }

    

    }
}
