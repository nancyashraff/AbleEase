using System;

namespace AbleEaseDomain.Exceptions
{
    /// <summary>
    /// Exception thrown when attempting to delete a program that has enrolled patients
    /// </summary>
    public class ProgramHasPatientsException : Exception
    {
        public Guid OrganizationSSN { get; }
        public int ProgramId { get; }
        public string ProgramName { get; }
        public int PatientCount { get; }

        public ProgramHasPatientsException(
            Guid organizationSSN,
            int programId,
            string programName,
            int patientCount)
            : base($"Cannot delete program '{programName}' (ID: {programId}) because it has {patientCount} patient(s) enrolled. Please remove all patients before deleting the program.")
        {
            OrganizationSSN = organizationSSN;
            ProgramId = programId;
            ProgramName = programName;
            PatientCount = patientCount;
        }
    }
}