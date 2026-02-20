using AbleEaseCore.DTOs.DetailedReportDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IDetailedReportService
    {
        Task<CaregiverPerformanceReport> GetCaregiverPerformanceReportAsync();
        Task<FinancialAidByOrganizationReport> GetFinancialAidByOrganizationReportAsync();
        Task<PatientProgramEnrollmentReport> GetPatientProgramEnrollmentReportAsync();
    }
}
