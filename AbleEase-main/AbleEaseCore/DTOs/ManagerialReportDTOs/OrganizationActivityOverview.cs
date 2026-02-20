using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.ManagerialReportDTOs
{
    public class OrganizationActivityOverview
    {
        public int TotalOrganizations { get; set; }
        public int TotalProgramsOffered { get; set; }
        public double AverageProgramsPerOrganization { get; set; }
        public int TotalCaregiversEmployed { get; set; }
        public double AverageCaregiversPerOrganization { get; set; }
        public string? LargestOrganizationName { get; set; }
        public int LargestOrganizationProgramCount { get; set; }
        public int LargestOrganizationCaregiverCount { get; set; }
        public int TotalFinancialAidsProvided { get; set; }
        public int OrganizationsWithNoPrograms { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
