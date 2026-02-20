using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.RelativesDTOs
{
    public class GetRelative
    {
        public Guid SSN { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactInfo { get; set; }
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public Guid PatientSSN { get; set; }
        public string? PatientName { get; set; }
    }
}
