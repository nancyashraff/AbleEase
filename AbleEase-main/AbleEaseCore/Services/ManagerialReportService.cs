using AbleEaseCore.DTOs.ManagerialReportDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using AbleEaseDomain.IRepositeries;
using AbleEaseInfrastructure.Repositeries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class ManagerialReportService : IManagerialReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ManagerialReportService> _logger;
        public ManagerialReportService(IUnitOfWork unitOfWork, ILogger<ManagerialReportService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<PatientStatisticsDashboard> GetPatientStatisticsDashboardAsync()
        {
            try
            {
                var patients = await _unitOfWork.Repository<Patient>().GetAllAsync();

                var totalPatients = patients.Count();
                var today = DateTime.Today;

                var averageAge = patients.Average(p =>
                {
                    var age = today.Year - p.BirthDate.Year;
                    if (p.BirthDate.Date > today.AddYears(-age)) age--;
                    return age;
                });

                var maleCount = patients.Count(p => p.Gender == Gender.Male);
                var femaleCount = patients.Count(p => p.Gender == Gender.Female);

                var patientsInPrograms = patients.Count(p => p.ProgramId.HasValue);

                return new PatientStatisticsDashboard
                {
                    TotalPatients = totalPatients,
                    AverageAge = Math.Round(averageAge, 1),
                    MaleCount = maleCount,
                    FemaleCount = femaleCount,
                    MalePercentage = Math.Round((double)maleCount / totalPatients * 100, 1),
                    FemalePercentage = Math.Round((double)femaleCount / totalPatients * 100, 1),
                    PatientsInPrograms = patientsInPrograms,
                    ProgramEnrollmentRate = Math.Round((double)patientsInPrograms / totalPatients * 100, 1)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating patient statistics dashboard");
                throw;
            }
        }

        // 2. Financial Overview Report
        public async Task<FinancialOverviewReport> GetFinancialOverviewReportAsync()
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>().GetAllAsync();

                var totalApplications = financialAids.Count();
                if (totalApplications == 0)
                {
                    return new FinancialOverviewReport { GeneratedAt = DateTime.UtcNow };
                }

                var approvedCount = financialAids.Count(f => f.ApprovalStatus == ApprovalStatus.Approved);
                var pendingCount = financialAids.Count(f => f.ApprovalStatus == ApprovalStatus.Pending);
                var rejectedCount = financialAids.Count(f => f.ApprovalStatus == ApprovalStatus.Rejected);

                var totalAmount = financialAids.Sum(f => f.percentage);

                return new FinancialOverviewReport
                {
                    TotalApplications = totalApplications,
                    ApprovedCount = approvedCount,
                    PendingCount = pendingCount,
                    RejectedCount = rejectedCount,
                    ApprovalRate = Math.Round((double)approvedCount / totalApplications * 100, 1),
                    PendingRate = Math.Round((double)pendingCount / totalApplications * 100, 1),
                    RejectionRate = Math.Round((double)rejectedCount / totalApplications * 100, 1),
                    AverageAidPerApplication = Math.Round(totalAmount / totalApplications, 2),
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating financial overview report");
                throw;
            }
        }

        // 3. Caregiver Workload Statistics
        public async Task<CaregiverWorkloadStatistics> GetCaregiverWorkloadStatisticsAsync()
        {
            try
            {
                var caregivers = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                            q => q.Include(c => c.patients),
                            q => q.Include(c => c.reports)
                        }
                    );

                var totalCaregivers = caregivers.Count();
                if (totalCaregivers == 0)
                {
                    return new CaregiverWorkloadStatistics { GeneratedAt = DateTime.UtcNow };
                }

                var patientCounts = caregivers.Select(c => c.patients?.Count ?? 0).ToList();
                var avgPatients = patientCounts.Average();
                var maxPatients = patientCounts.Max();
                var minPatients = patientCounts.Min();

                var mostLoaded = caregivers
                    .OrderByDescending(c => c.patients?.Count ?? 0)
                    .FirstOrDefault();

                var caregiversWithZero = caregivers.Count(c => (c.patients?.Count ?? 0) == 0);
                var totalReports = caregivers.Sum(c => c.reports?.Count ?? 0);
                var avgReports = (double)totalReports / totalCaregivers;

                var caregiversWithOrg = caregivers.Count(c => c.OrganizationSSN.HasValue);

                return new CaregiverWorkloadStatistics
                {
                    TotalCaregivers = totalCaregivers,
                    AveragePatientsPerCaregiver = Math.Round(avgPatients, 1),
                    MaxPatientsPerCaregiver = maxPatients,
                    MinPatientsPerCaregiver = minPatients,
                    MostLoadedCaregiverName = mostLoaded?.Name,
                    CaregiversWithZeroPatients = caregiversWithZero,
                    TotalReportsGenerated = totalReports,
                    AverageReportsPerCaregiver = Math.Round(avgReports, 1),
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating caregiver workload statistics");
                throw;
            }
        }

        // 4. Program Enrollment Statistics
        public async Task<ProgramEnrollmentStatistics> GetProgramEnrollmentStatisticsAsync()
        {
            try
            {
                var programs = await _unitOfWork.Repository<Program>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Program>, IQueryable<Program>>[]
                        {
                            q => q.Include(p => p.patients)
                        }
                    );

                var totalPrograms = programs.Count();
                if (totalPrograms == 0)
                {
                    return new ProgramEnrollmentStatistics { GeneratedAt = DateTime.UtcNow };
                }

                var activePrograms = programs.Count(p => p.status == ProgressStatus.Started);
                var inactivePrograms = totalPrograms - activePrograms;
                var totalEnrolled = programs.Sum(p => p.patients?.Count ?? 0);
                var avgPatients = (double)totalEnrolled / totalPrograms;

                var mostPopular = programs
                    .OrderByDescending(p => p.patients?.Count ?? 0)
                    .FirstOrDefault();

                var leastPopular = programs
                    .Where(p => (p.patients?.Count ?? 0) > 0)
                    .OrderBy(p => p.patients?.Count ?? 0)
                    .FirstOrDefault();

                var programsWithNoPatients = programs.Count(p => (p.patients?.Count ?? 0) == 0);

                return new ProgramEnrollmentStatistics
                {
                    TotalPrograms = totalPrograms,
                    ActivePrograms = activePrograms,
                    InactivePrograms = inactivePrograms,
                    TotalEnrolledPatients = totalEnrolled,
                    AveragePatientsPerProgram = Math.Round(avgPatients, 1),
                    MostPopularProgramName = mostPopular?.Name,
                    MostPopularProgramPatientCount = mostPopular?.patients?.Count ?? 0,
                    LeastPopularProgramName = leastPopular?.Name,
                    LeastPopularProgramPatientCount = leastPopular?.patients?.Count ?? 0,
                    ProgramsWithNoPatients = programsWithNoPatients,
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating program enrollment statistics");
                throw;
            }
        }

        // 5. Payment Statistics
        public async Task<PaymentStatistics> GetPaymentStatisticsAsync()
        {
            try
            {
                var payments = await _unitOfWork.Repository<Payment>().GetAllAsync();

                var totalPayments = payments.Count();
                if (totalPayments == 0)
                {
                    return new PaymentStatistics { GeneratedAt = DateTime.UtcNow };
                }

                var now = DateTime.UtcNow;
                var thisMonth = payments.Where(p => p.date.Year == now.Year && p.date.Month == now.Month);
                var thisYear = payments.Where(p => p.date.Year == now.Year);

                var totalAmount = payments.Sum(p => p.amount);
                var avgAmount = totalAmount / totalPayments;

                var approved = payments.Count(p => p.approvalStatus == ApprovalStatus.Approved);
                var pending = payments.Count(p => p.approvalStatus == ApprovalStatus.Pending);
                var rejected = payments.Count(p => p.approvalStatus == ApprovalStatus.Rejected);

                return new PaymentStatistics
                {
                    TotalPaymentsAllTime = totalPayments,
                    PaymentsThisMonth = thisMonth.Count(),
                    PaymentsThisYear = thisYear.Count(),
                    TotalAmountAllTime = Math.Round(totalAmount, 2),
                    TotalAmountThisMonth = Math.Round(thisMonth.Sum(p => p.amount), 2),
                    TotalAmountThisYear = Math.Round(thisYear.Sum(p => p.amount), 2),
                    AveragePaymentAmount = Math.Round(avgAmount, 2),
                    LargestPayment = Math.Round(payments.Max(p => p.amount), 2),
                    SmallestPayment = Math.Round(payments.Min(p => p.amount), 2),
                    ApprovedPayments = approved,
                    PendingPayments = pending,
                    RejectedPayments = rejected,
                    ApprovalRate = Math.Round((double)approved / totalPayments * 100, 1),
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating payment statistics");
                throw;
            }
        }

        // 6. Report Generation Statistics
        public async Task<ReportGenerationStatistics> GetReportGenerationStatisticsAsync()
        {
            try
            {
                var reports = await _unitOfWork.Repository<Report>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Report>, IQueryable<Report>>[]
                        {
                            q => q.Include(r => r.caregiver)
                        }
                    );

                var totalReports = reports.Count();
                if (totalReports == 0)
                {
                    return new ReportGenerationStatistics { GeneratedAt = DateTime.UtcNow };
                }

                var now = DateTime.UtcNow;
                var thisMonth = reports.Count(r => r.date.Year == now.Year && r.date.Month == now.Month);
                var quarterStart = new DateTime(now.Year, ((now.Month - 1) / 3) * 3 + 1, 1);
                var thisQuarter = reports.Count(r => r.date >= quarterStart);
                var thisYear = reports.Count(r => r.date.Year == now.Year);

                var caregivers = await _unitOfWork.Repository<Caregiver>().GetAllAsync();
                var totalCaregivers = caregivers.Count();
                var avgPerCaregiver = totalCaregivers > 0 ? (double)totalReports / totalCaregivers : 0;

                var mostActive = reports
                    .GroupBy(r => r.CaregiverSSN)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                var leastReports = reports
                    .GroupBy(r => r.CaregiverSSN)
                    .Min(g => g.Count());

                var patients = await _unitOfWork.Repository<Patient>().GetAllAsync();
                var avgPerPatient = patients.Count() > 0 ? (double)totalReports / patients.Count() : 0;

                var caregiversWithReports = reports.Select(r => r.CaregiverSSN).Distinct().Count();
                var caregiversWithNo = totalCaregivers - caregiversWithReports;

                return new ReportGenerationStatistics
                {
                    TotalReports = totalReports,
                    ReportsThisMonth = thisMonth,
                    ReportsThisQuarter = thisQuarter,
                    ReportsThisYear = thisYear,
                    AverageReportsPerCaregiver = Math.Round(avgPerCaregiver, 1),
                    MostActiveCaregiverName = mostActive?.FirstOrDefault()?.caregiver?.Name,
                    MostActiveCaregiverReportCount = mostActive?.Count() ?? 0,
                    LeastReportsGenerated = leastReports,
                    AverageReportsPerPatient = Math.Round(avgPerPatient, 1),
                    CaregiversWithNoReports = caregiversWithNo,
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating report generation statistics");
                throw;
            }
        }

        // 7. Organization Activity Overview
        public async Task<OrganizationActivityOverview> GetOrganizationActivityOverviewAsync()
        {
            try
            {
                var organizations = await _unitOfWork.Repository<Organization>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Organization>, IQueryable<Organization>>[]
                        {
                            q => q.Include(o => o.Programs),
                            q => q.Include(o => o.caregivers),
                            q => q.Include(o => o.financialAids)
                        }
                    );

                var totalOrgs = organizations.Count();
                if (totalOrgs == 0)
                {
                    return new OrganizationActivityOverview { GeneratedAt = DateTime.UtcNow };
                }

                var totalPrograms = organizations.Sum(o => o.Programs?.Count ?? 0);
                var avgPrograms = (double)totalPrograms / totalOrgs;

                var totalCaregivers = organizations.Sum(o => o.caregivers?.Count ?? 0);
                var avgCaregivers = (double)totalCaregivers / totalOrgs;

                var largest = organizations
                    .OrderByDescending(o => o.Programs?.Count ?? 0)
                    .ThenByDescending(o => o.caregivers?.Count ?? 0)
                    .FirstOrDefault();

                var totalFinancial = organizations.Sum(o => o.financialAids?.Count ?? 0);
                var orgsWithNoPrograms = organizations.Count(o => (o.Programs?.Count ?? 0) == 0);

                return new OrganizationActivityOverview
                {
                    TotalOrganizations = totalOrgs,
                    TotalProgramsOffered = totalPrograms,
                    AverageProgramsPerOrganization = Math.Round(avgPrograms, 1),
                    TotalCaregiversEmployed = totalCaregivers,
                    AverageCaregiversPerOrganization = Math.Round(avgCaregivers, 1),
                    LargestOrganizationName = largest?.Name,
                    LargestOrganizationProgramCount = largest?.Programs?.Count ?? 0,
                    LargestOrganizationCaregiverCount = largest?.caregivers?.Count ?? 0,
                    TotalFinancialAidsProvided = totalFinancial,
                    OrganizationsWithNoPrograms = orgsWithNoPrograms,
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating organization activity overview");
                throw;
            }
        }
        // 8. Medical Records Statistics
        public async Task<MedicalRecordsStatistics> GetMedicalRecordsStatisticsAsync()
        {
            try
            {
                var medicalInfos = await _unitOfWork.Repository<MedicalInfo>()
                .GetWithAdvancedIncludesAsync(
                predicate: null,
                includes: new Func<IQueryable<MedicalInfo>, IQueryable<MedicalInfo>>[]
                {
                    q => q.Include(m => m.Relative)
                });
                var totalRecords = medicalInfos.Count();
                var patients = await _unitOfWork.Repository<Patient>().GetAllAsync();
                var totalPatients = patients.Count();

                if (totalRecords == 0)
                {
                    return new MedicalRecordsStatistics { GeneratedAt = DateTime.UtcNow };
                }

                var avgPerPatient = totalPatients > 0 ? (double)totalRecords / totalPatients : 0;

                var now = DateTime.UtcNow;
                var thisMonth = medicalInfos.Count(m => m.endDate.Year == now.Year && m.endDate.Month == now.Month);
                var thisYear = medicalInfos.Count(m => m.endDate.Year == now.Year);

                var patientsWithRecords = medicalInfos.Select(m => m.PatientSSN).Distinct().Count();
                var patientsWithoutRecords = totalPatients - patientsWithRecords;

                var mostActiveRelative = medicalInfos
                    .Where(m => m.RelativeSSN.HasValue)
                    .GroupBy(m => m.RelativeSSN)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                var maxPerPatient = medicalInfos
                    .GroupBy(m => m.PatientSSN)
                    .Max(g => g.Count());

                var recordsByRelatives = medicalInfos.Count(m => m.RelativeSSN.HasValue);

                return new MedicalRecordsStatistics
                {
                    TotalMedicalRecords = totalRecords,
                    AverageRecordsPerPatient = Math.Round(avgPerPatient, 1),
                    RecordsAddedThisMonth = thisMonth,
                    RecordsAddedThisYear = thisYear,
                    MostActiveRelativeName = mostActiveRelative?.FirstOrDefault()?.Relative?.Name,
                    MostActiveRelativeRecordCount = mostActiveRelative?.Count() ?? 0,
                    MaxRecordsPerPatient = maxPerPatient,
                    RecordsAddedByRelatives = recordsByRelatives,
                    GeneratedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating medical records statistics");
                throw;
            }
        }
    }
}
