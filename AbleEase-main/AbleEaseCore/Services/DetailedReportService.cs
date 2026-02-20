using AbleEaseCore.DTOs.DetailedReportDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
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
    public class DetailedReportService : IDetailedReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DetailedReportService> _logger;
        public DetailedReportService(IUnitOfWork unitOfWork, ILogger<DetailedReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<CaregiverPerformanceReport> GetCaregiverPerformanceReportAsync()
        {
            try
            {
                var caregivers = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                    q => q.Include(c => c.organization),
                    q => q.Include(c => c.patients),
                    q => q.Include(c => c.reports)
                        }
                    );

                var rows = caregivers
                    .OrderBy(c => c.organization?.Name)
                    .ThenByDescending(c => c.patients.Count)
                    .Select(c => new CaregiverPerformanceRow
                    {
                        OrganizationName = c.organization?.Name ?? "No Organization",
                        CaregiverSSN = c.SSN,
                        CaregiverName = c.Name ?? string.Empty,
                        PatientCount = c.patients?.Count ?? 0,
                        ReportCount = c.reports?.Count ?? 0,
                        AverageReportsPerMonth = c.reports?.Count > 0
                            ? Math.Round((double)c.reports.Count / 3, 1)
                            : 0
                    })
                    .ToList();

                return new CaregiverPerformanceReport
                {
                    Rows = rows,
                    Summary = new CaregiverPerformanceSummary
                    {
                        TotalOrganizations = caregivers.Select(c => c.OrganizationSSN).Distinct().Count(),
                        TotalCaregivers = rows.Count,
                        TotalPatients = rows.Sum(r => r.PatientCount),
                        TotalReports = rows.Sum(r => r.ReportCount)
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating caregiver performance report");
                throw;
            }
        }
        // 2. Financial Aid By Organization Report
        public async Task<FinancialAidByOrganizationReport> GetFinancialAidByOrganizationReportAsync()
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<FinancialAid>, IQueryable<FinancialAid>>[]
                        {
                        q => q.Include(f => f.organization)
                        }
                    );

                var grouped = financialAids
                    .Where(f => f.OrganizationSSN.HasValue)
                    .GroupBy(f => new
                    {
                        f.OrganizationSSN,
                        OrganizationName = f.organization!.Name,
                        f.ApprovalStatus
                    })
                    .Select(g => new
                    {
                        g.Key.OrganizationSSN,
                        g.Key.OrganizationName,
                        g.Key.ApprovalStatus,
                        Count = g.Count(),
                        TotalAmount = g.Sum(f => f.percentage),
                        AvgAmount = g.Average(f => f.percentage)
                    })
                    .OrderBy(x => x.OrganizationName)
                    .ThenBy(x => x.ApprovalStatus);

                var rows = new List<FinancialAidByOrganizationRow>();

                foreach (var item in grouped)
                {
                    var orgTotal = financialAids
                        .Count(f => f.OrganizationSSN == item.OrganizationSSN);

                    rows.Add(new FinancialAidByOrganizationRow
                    {
                        OrganizationName = item.OrganizationName ?? string.Empty,
                        OrganizationSSN = item.OrganizationSSN!.Value,
                        Status = item.ApprovalStatus,
                        ApplicationCount = item.Count,
                        Percentage = Math.Round((double)item.Count / orgTotal * 100, 1)
                    });
                }

                var totalApps = rows.Sum(r => r.ApplicationCount);
                var approvedApps = rows
                    .Where(r => r.Status == ApprovalStatus.Approved)
                    .Sum(r => r.ApplicationCount);

                return new FinancialAidByOrganizationReport
                {
                    Rows = rows,
                    Summary = new FinancialAidByOrganizationSummary
                    {
                        TotalOrganizations = rows.Select(r => r.OrganizationSSN).Distinct().Count(),
                        TotalApplications = totalApps,
                        OverallApprovalRate = totalApps > 0
                            ? Math.Round((double)approvedApps / totalApps * 100, 1)
                            : 0
                    },
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating financial aid by organization report");
                throw;
            }
        }

        // 3. Patient Program Enrollment Report
        public async Task<PatientProgramEnrollmentReport> GetPatientProgramEnrollmentReportAsync()
        {
            try
            {
                var patients = await _unitOfWork.Repository<Patient>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: p => p.ProgramId.HasValue,
                        includes: new Func<IQueryable<Patient>, IQueryable<Patient>>[]
                        {
                        q => q.Include(p => p.Program),
                        q => q.Include(p => p.Caregiver)
                        }
                    );

                var rows = patients
                    .OrderBy(p => p.Program!.Name)
                    .ThenBy(p => p.Name)
                    .Select(p =>
                    {
                        var enrollmentDate = p.Program.startDate;

                        return new PatientProgramEnrollmentRow
                        {
                            ProgramName = p.Program?.Name ?? string.Empty,
                            ProgramOrganizationSSN = p.ProgramOrganizationSSN!.Value,
                            ProgramId = p.ProgramId!.Value,
                            PatientName = p.Name ?? string.Empty,
                            PatientSSN = p.SSN,
                            EnrollmentDate = enrollmentDate,
                            Status = Convert.ToString(p.Program.status),
                            CaregiverName = p.Caregiver?.Name
                        };
                    })
                    .ToList();

                var uniquePrograms = rows.Select(r => new { r.ProgramOrganizationSSN, r.ProgramId }).Distinct().Count();

                return new PatientProgramEnrollmentReport
                {
                    Rows = rows,
                    Summary = new PatientProgramEnrollmentSummary
                    {
                        TotalPrograms = uniquePrograms,
                        TotalEnrollments = rows.Count
                    },
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating patient program enrollment report");
                throw;
            }
        }
    }
}
