using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.PhysicalTherapyDTOs
{
    public class PatientSummaryTherapy
    {

        public Guid SSN { get; set; }

        public string? PatientName { get; set; }

        public string? ContactInfo { get; set; }

        public Gender gender { get; set; }




    }
}
