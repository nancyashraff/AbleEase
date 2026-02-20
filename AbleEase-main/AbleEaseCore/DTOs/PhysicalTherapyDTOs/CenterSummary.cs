using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PhysicalTherapyDTOs
{
    public class CenterSummary
    {
        public Guid SSN { get; set; }

        public string? Name { get; set; }

        public string? Location { get; set; }
        public string? ContactInfo { get; set; }

        public string? imgaeUrl { get; set; }



    }
}
