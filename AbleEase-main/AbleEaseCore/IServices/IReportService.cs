using AbleEaseCore.DTOs.ReportDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IReportService
    {
        Task<GetReport> AddReportAsync(AddReport addReport);
        Task<GetReport?> GetReportByIdAsync(Guid id);
        Task<IEnumerable<GetReport>> GetAllReportsAsync();
        Task<GetReport> UpdateReportAsync(Guid id, UpdateReport updateReport);
        Task<bool> DeleteReportAsync(Guid id);
        Task<(IEnumerable<GetReport> Reports, int totalCount)> GetPagedReportsAsync(
            int pageNumber, int pageSize);
        Task<IEnumerable<GetReport>> GetReportsByPatientAsync(Guid patientSSN);
        Task<IEnumerable<GetReport>> GetReportsByCaregiverAsync(Guid caregiverSSN);
        Task<IEnumerable<GetReport>> GetReportsByProgramAsync(Guid organizationSSN, int programId);
        Task<IEnumerable<GetReport>> GetReportsByOrganizationAsync(Guid organizationSSN);
    }
}
