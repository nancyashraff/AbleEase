using AbleEaseDomain.Entities;

namespace AbleEaseCore.DTOs.PhysiotherapyCenterDTOs
{
    public class GetCenter
    {


       public Guid SSN { get; set; }
        public string? Name { get; set; }

       

        public string? Location { get; set; }


        public string? ImageUrl { get; set; }


        
        public string? ContactInfo { get; set; }

      public  List<TherapySummary>? physicalTherapies { get; set; } = new List<TherapySummary>();

    }
}
