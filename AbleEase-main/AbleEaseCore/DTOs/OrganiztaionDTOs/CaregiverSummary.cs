namespace AbleEaseCore.DTOs.OrganiztaionDTOs
{
    public partial class GetOrganization
    {
        public class CaregiverSummary
        {
            public Guid SSN { get; set; }
            public string? Name { get; set; }
        }
    }
}
