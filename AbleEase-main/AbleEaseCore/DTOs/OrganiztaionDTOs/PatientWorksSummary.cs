namespace AbleEaseCore.DTOs.OrganiztaionDTOs
{
    public partial class GetOrganization
    {
        public class PatientWorksSummary
        {
            public Guid PatientSSN { get; set; }
            public string? PatientName { get; set; }
        }
    }
}
