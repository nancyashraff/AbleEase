using AbleEaseDomain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.OrganiztaionDTOs
{
    public partial class GetOrganization
    {

        public Guid SSN { get; set; }

        public string? Name { get; set; }

        public string? Address { get; set; }

        public string? ContactInfo { get; set; }

        public string? ImageUrl { get; set; }


        public List<ProgramSummary>? Programs { get; set; }
        public List<FinancialAidSummary>? FinancialAids { get; set; }
        public List<CaregiverSummary>? Caregivers { get; set; }
        public List<PatientWorksSummary>? PatientsWorking { get; set; }
    }
}
