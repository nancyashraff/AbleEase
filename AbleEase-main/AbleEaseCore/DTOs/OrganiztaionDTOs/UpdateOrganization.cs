using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System.ComponentModel.DataAnnotations;

namespace AbleEaseCore.DTOs.OrganiztaionDTOs
{
    public class UpdateOrganization
    {
       
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string? Name { get; set; }

        [StringLength(250, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 250 characters")]
        public string? Address { get; set; }

        [StringLength(50, ErrorMessage = "Contact info cannot exceed 50 characters")]
        [Phone(ErrorMessage = "Please provide a valid phone number")]
        public string? ContactInfo { get; set; }
        public IFormFile? Image { get; set; }


    }

}
