namespace AbleEaseDomain.Entities
{
    public class Organization : User
    {
        public List<Program> Programs { get; set; } = new List<Program>();
        public List<FinancialAid> financialAids { get; set; } = new List<FinancialAid>();
        public List<Caregiver> caregivers { get; set; } = new List<Caregiver>();
        public List<PatientWorksAtOrganization> patientWorksAts { get; set; } = new List<PatientWorksAtOrganization>();

        public string? ImageUrl { get; set; }
    }
}