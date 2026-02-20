namespace AbleEaseDomain.Entities
{
    public class Assessment
    {
        // Composite Key: ProgramOrganizationSSN + ProgramId + Id
        public Guid ProgramOrganizationSSN { get; set; }
        public int ProgramId { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // Required parent (identifying relationship)
        public Program program { get; set; } = null!;
        public List<AssessmentPatient> assessmentPatients { get; set; } = new List<AssessmentPatient>();
    }
}