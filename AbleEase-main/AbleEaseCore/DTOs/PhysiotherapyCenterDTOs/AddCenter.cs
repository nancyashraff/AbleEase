using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PhysiotherapyCenterDTOs
{
    public class AddCenter
    {


        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(250, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 250 characters")]

        public string? Location { get; set; }
        public IFormFile? Image { get; set; }



        [Required(ErrorMessage = "Contact information is required")]
        [StringLength(50, ErrorMessage = "Contact info cannot exceed 50 characters")]
        [Phone(ErrorMessage = "Please provide a valid phone number")]
        public string? ContactInfo { get; set; }

    }
}
