using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.MedicalInfoDTOs
{
    public class GetMedicalInfo
    {
        public Guid PatientSSN { get; set; }
        public int Id { get; set; }
        public string? DoctorName { get; set; }
        public string? Diagnosis { get; set; }
        public string? TherapyDeatils { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public Guid? RelativeSSN { get; set; }
        public string? RelativeName { get; set; }
        public string? PatientName { get; set; }
    }
}
