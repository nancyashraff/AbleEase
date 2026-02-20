namespace AbleEaseCore.DTOs.PatientWorksDto
{
    public class GetPatientWork
    {
        public Guid PatientSSN { get; set; }
        public Guid OrganizationSSN { get; set; }
        public string? PatientName { get; set; }
        public string? OrganizationName { get; set; }
        public string? JobTitle { get; set; }
        public double Salary { get; set; }
        public DateTime StartDate { get; set; }
    }

}
