using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PhysiotherapyCenterDTOs
{
    public class TherapySummary
    {


        public Guid Id { get; set; }

        public string? Name { get; set; }
        public int duration { get; set; }

        public double PricePerHour { get; set; }

        public string? Doctorname { get; set; }
        public string? therapyDetails { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime? Date { get; set; }

        public Guid? PatientSSN { get; set; }
    }
}
