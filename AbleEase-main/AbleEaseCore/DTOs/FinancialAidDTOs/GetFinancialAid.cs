using AbleEaseDomain.Enums;

namespace AbleEaseCore.DTOs.FinancialAidDTOs
{
    public class GetFinancialAid
    {
        public Guid Id { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public double percentage { get; set; }
        public string NationalID { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime ApplicationDate { get; set; }

        public Guid PatientSSN { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public Guid OrganizationSSN { get; set; }
        public string OrganizationName { get; set; } = string.Empty;

        public int? ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
    }
}
