using AbleEaseDomain.Enums;

namespace AbleEaseCore.DTOs.ProgramDTOs
{
    public class GetProgram
    {
        public Guid OrganizationSSN { get; set; }
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ProgressStatus Status { get; set; }
        public double Price { get; set; }

        public string? ImageUrl { get; set; }
        public string? Location { get; set; }
        public List<PatientSummary>? Patients { get; set; }
      
    }



}
