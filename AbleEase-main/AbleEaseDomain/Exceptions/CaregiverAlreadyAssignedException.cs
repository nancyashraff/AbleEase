public class CaregiverAlreadyAssignedException : Exception
{
    public Guid CaregiverSSN { get; }
    public string CaregiverName { get; }
    public Guid CurrentOrganizationSSN { get; }
    public string? CurrentOrganizationName { get; }

    public CaregiverAlreadyAssignedException(
        Guid caregiverSSN,
        string caregiverName,
        Guid currentOrganizationSSN,
        string? currentOrganizationName = null)
        : base($"Caregiver '{caregiverName}' (SSN: {caregiverSSN}) is already assigned to organization '{currentOrganizationName ?? currentOrganizationSSN.ToString()}'. Please unassign the caregiver from the current organization before assigning to a new one.")
    {
        CaregiverSSN = caregiverSSN;
        CaregiverName = caregiverName;
        CurrentOrganizationSSN = currentOrganizationSSN;
        CurrentOrganizationName = currentOrganizationName;
    }
}