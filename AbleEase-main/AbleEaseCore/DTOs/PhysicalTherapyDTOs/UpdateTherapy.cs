using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System.ComponentModel.DataAnnotations;

namespace AbleEaseCore.DTOs.PhysicalTherapyDTOs
{
    public class UpdateTherapy
    {

        [Required( ErrorMessage = "Id is requied")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string? Name { get; set; }

        [RegularExpression("^[0-9]*$", ErrorMessage = "Value must be a number.")]
        public int duration { get; set; }  //in minutes

        [RegularExpression("^[0-9]*$", ErrorMessage = "Value must be a number.")]
        public double PricePerHour { get; set; }

        public IFormFile? Image { get; set; }



        [Required(ErrorMessage = "Doctor name is required")]


        public string? Doctorname { get; set; }

        [Required(ErrorMessage = " Therapy details is required")]

        public string? therapyDetails { get; set; }

        [Required(ErrorMessage = "Therapy date is required")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }


        public Guid? PatientSSN { get; set; }


        [Required(ErrorMessage = "Name is required")]

        public Guid? CenterID { get; set; }


    }


}
