using System;

namespace AbleEaseCore.DTOs.PatientDTOs
{
    public class ComprehensivePatientSummary
    {
        public Guid PatientSSN { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateTime PatientDateOfBirth { get; set; }
        public string? LatestAssessmentType { get; set; }
        public int TotalPaymentsCount { get; set; }
        public double TotalPaymentsAmount { get; set; }

        // Calculated property
        public int Age => CalculateAge(PatientDateOfBirth);

        private int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}