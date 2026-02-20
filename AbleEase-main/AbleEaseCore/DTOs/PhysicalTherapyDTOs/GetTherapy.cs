using AbleEaseDomain.Entities;

namespace AbleEaseCore.DTOs.PhysicalTherapyDTOs
{
    public class GetTherapy
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }
        public int duration { get; set; }

        public double PricePerHour { get; set; }

        public string? Doctorname { get; set; }
        public string? therapyDetails { get; set; }

        public DateTime? Date { get; set; }

        public Guid? PatientSSN { get; set; }
        public PatientSummaryTherapy? patient { get; set; }

        public string? ImageUrl { get; set; }

        public Guid? CenterID { get; set; }

        public CenterSummary? center { get; set; }
    }


}
