using AbleEaseCore.DTOs.ReportDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReportService> _logger;

        public ReportService(IUnitOfWork unitOfWork, ILogger<ReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<GetReport> AddReportAsync(AddReport addReport)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patient = await _unitOfWork.Repository<Patient>()
                    .FirstOrDefaultAsync(p => p.SSN == addReport.PatientSSN);

                if (patient == null)
                {
                    throw new ArgumentException($"Patient with SSN {addReport.PatientSSN} not found");
                }

                if (!patient.CaregiverSSN.HasValue)
                {
                    throw new InvalidOperationException(
                        $"Patient with SSN {addReport.PatientSSN} does not have an assigned caregiver. " +
                        "A caregiver must be assigned before creating a report.");
                }

                var caregiverExists = await _unitOfWork.Repository<Caregiver>()
                    .ExistsAsync(c => c.SSN == patient.CaregiverSSN.Value);

                if (!caregiverExists)
                {
                    throw new InvalidOperationException(
                        $"The assigned caregiver (SSN: {patient.CaregiverSSN}) no longer exists");
                }

                var programExists = await _unitOfWork.Repository<Program>()
                    .ExistsAsync(p => p.OrganizationSSN == addReport.ProgramOrganizationSSN
                                   && p.Id == addReport.ProgramId);

                if (!programExists)
                {
                    throw new ArgumentException(
                        $"Program not found with Organization SSN {addReport.ProgramOrganizationSSN} " +
                        $"and Program ID {addReport.ProgramId}");
                }

                var reportId = Guid.NewGuid();

                var report = new Report
                {
                    Id = reportId,
                    Subject = addReport.Subject,
                    Content = addReport.Content,
                    date = DateTime.UtcNow,
                    PatientSSN = addReport.PatientSSN,
                    CaregiverSSN = patient.CaregiverSSN.Value,
                    ProgramOrganizationSSN = addReport.ProgramOrganizationSSN,
                    ProgramId = addReport.ProgramId
                };

                await _unitOfWork.Repository<Report>().AddAsync(report);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation(
                    "Report created successfully with ID: {ReportId} for Patient: {PatientSSN} by Caregiver: {CaregiverSSN}",
                    reportId, addReport.PatientSSN, patient.CaregiverSSN);

                return await GetReportByIdAsync(reportId)
                    ?? throw new InvalidOperationException("Failed to retrieve created Report");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating Report");
                throw;
            }
        }

        public async Task<GetReport?> GetReportByIdAsync(Guid id)
        {
            try
            {
                var reports = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => r.Id == id,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                var reportEntity = reports.FirstOrDefault();

                if (reportEntity == null)
                    return null;

                return MapToGetReport(reportEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Report with ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetReport>> GetAllReportsAsync()
        {
            try
            {
                var reportEntities = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                return reportEntities
                    .Select(MapToGetReport)
                    .OrderByDescending(r => r.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all Reports");
                throw;
            }
        }

        public async Task<(IEnumerable<GetReport> Reports, int totalCount)> GetPagedReportsAsync(
            int pageNumber, int pageSize)
        {
            try
            {
                var (reports, totalCount) = await _unitOfWork.Repository<Report>()
                    .GetPagedAsync(
                        pageNumber,
                        pageSize,
                        orderBy: q => q.OrderByDescending(r => r.date)
                    );

                var ids = reports.Select(r => r.Id).ToList();

                var fullReports = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => ids.Contains(r.Id),
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                var result = fullReports
                    .Select(MapToGetReport)
                    .OrderByDescending(r => r.Date)
                    .ToList();

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged Reports");
                throw;
            }
        }

        public async Task<IEnumerable<GetReport>> GetReportsByPatientAsync(Guid patientSSN)
        {
            try
            {
                var reportEntities = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => r.PatientSSN == patientSSN,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                return reportEntities
                    .Select(MapToGetReport)
                    .OrderByDescending(r => r.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Reports for Patient: {PatientSSN}", patientSSN);
                throw;
            }
        }

        public async Task<IEnumerable<GetReport>> GetReportsByCaregiverAsync(Guid caregiverSSN)
        {
            try
            {
                var reportEntities = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => r.CaregiverSSN == caregiverSSN,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                return reportEntities
                    .Select(MapToGetReport)
                    .OrderByDescending(r => r.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Reports for Caregiver: {CaregiverSSN}", caregiverSSN);
                throw;
            }
        }

        public async Task<IEnumerable<GetReport>> GetReportsByProgramAsync(Guid organizationSSN, int programId)
        {
            try
            {
                var reportEntities = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => r.ProgramOrganizationSSN == organizationSSN
                                     && r.ProgramId == programId,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                return reportEntities
                    .Select(MapToGetReport)
                    .OrderByDescending(r => r.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving Reports for Program: {OrganizationSSN}-{ProgramId}",
                    organizationSSN, programId);
                throw;
            }
        }

        public async Task<IEnumerable<GetReport>> GetReportsByOrganizationAsync(Guid organizationSSN)
        {
            try
            {
                var reportEntities = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => r.ProgramOrganizationSSN == organizationSSN,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.patient),
                            q => q.Include(r => r.caregiver),
                            q => q.Include(r => r.program)
                                  .ThenInclude(p => p.organization)
                        }
                    );

                return reportEntities
                    .Select(MapToGetReport)
                    .OrderByDescending(r => r.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Reports for Organization: {OrganizationSSN}",
                    organizationSSN);
                throw;
            }
        }

        public async Task<GetReport> UpdateReportAsync(Guid id, UpdateReport updateReport)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var report = await _unitOfWork.Repository<Report>()
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (report == null)
                    throw new KeyNotFoundException($"Report with ID {id} not found");

                if (!string.IsNullOrWhiteSpace(updateReport.Subject))
                    report.Subject = updateReport.Subject;

                if (!string.IsNullOrWhiteSpace(updateReport.Content))
                    report.Content = updateReport.Content;

                await _unitOfWork.Repository<Report>().UpdateAsync(report);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Report updated successfully with ID: {Id}", id);

                var updatedReportDto = await GetReportByIdAsync(id);

                if (updatedReportDto == null)
                {
                    throw new InvalidOperationException($"Failed to retrieve updated Report with ID: {id}");
                }

                return updatedReportDto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating Report with ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteReportAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var report = await _unitOfWork.Repository<Report>()
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (report == null)
                    return false;

                await _unitOfWork.Repository<Report>().DeleteAsync(report);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Report deleted successfully with ID: {Id}", id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting Report with ID: {Id}", id);
                throw;
            }
        }
        private GetReport MapToGetReport(Report reportEntity)
        {
            return new GetReport
            {
                Id = reportEntity.Id,
                Subject = reportEntity.Subject ?? string.Empty,
                Content = reportEntity.Content ?? string.Empty,
                Date = reportEntity.date,
                PatientSSN = reportEntity.PatientSSN,
                PatientName = reportEntity.patient?.Name,
                CaregiverSSN = reportEntity.CaregiverSSN,
                CaregiverName = reportEntity.caregiver?.Name,
                ProgramOrganizationSSN = reportEntity.ProgramOrganizationSSN,
                ProgramId = reportEntity.ProgramId,
                ProgramName = reportEntity.program?.Name,
                OrganizationName = reportEntity.program?.organization?.Name
            };
        }
    }
}
