namespace AbleEaseCore.DTOs.OrganiztaionDTOs
{
    public partial class GetOrganization
    {
        public class FinancialAidSummary
        {
            public Guid ID { get; set; }
            public string? AidName { get; set; }

            public double percentage { get; set; }
        }
    }
}
