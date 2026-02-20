using AbleEaseCore.DTOs.ManagerialReportDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IManagerialReportService
    {
        Task<PatientStatisticsDashboard> GetPatientStatisticsDashboardAsync();
        Task<FinancialOverviewReport> GetFinancialOverviewReportAsync();
        Task<CaregiverWorkloadStatistics> GetCaregiverWorkloadStatisticsAsync();
        Task<ProgramEnrollmentStatistics> GetProgramEnrollmentStatisticsAsync();
        Task<PaymentStatistics> GetPaymentStatisticsAsync();
        Task<ReportGenerationStatistics> GetReportGenerationStatisticsAsync();
        Task<OrganizationActivityOverview> GetOrganizationActivityOverviewAsync();
        Task<MedicalRecordsStatistics> GetMedicalRecordsStatisticsAsync();
    }
}
