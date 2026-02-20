using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PhysicalTherapyDTOs
{
    public class AddTherapy
    {

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string? Name { get; set; }

        [RegularExpression("^[0-9]*$", ErrorMessage = "Value must be a number.")]
        public int duration { get; set; }  //in minutes

        [RegularExpression("^[0-9]*$", ErrorMessage = "Value must be a number.")]
        public double PricePerHour { get; set; }



        [Required(ErrorMessage = "Doctor name is required")]


        public string? Doctorname { get; set; }

        [Required(ErrorMessage = " Therapy details is required")]

        public string? therapyDetails { get; set; }

        [Required(ErrorMessage = "Therapy date is required")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }
       

        public Guid? PatientSSN { get; set; }

        public IFormFile? Image { get; set; }
        

        public Guid? CenterID { get; set; }


    }


}
