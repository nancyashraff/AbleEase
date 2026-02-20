using AbleEaseCore.DTOs.FinancialAidDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using AbleEaseDomain.IRepositeries;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class FinancialAidService : IFinancialAidService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FinancialAidService> _logger;

        private readonly Func<IQueryable<FinancialAid>, IQueryable<FinancialAid>>[] FinancialAidIncludes =
            new Func<IQueryable<FinancialAid>, IQueryable<FinancialAid>>[]
        {
            q => q.Include(f => f.patient!).ThenInclude(p => p.Program!), 
            q => q.Include(f => f.organization!)
        };

        public FinancialAidService(IUnitOfWork unitOfWork, ILogger<FinancialAidService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<GetFinancialAid> AddFinancialAidAsync(AddFinancialAid addFinancialAid)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // 1. Validate Patient exists and fetch for navigation property (including its linked Program)
                var patientResults = await _unitOfWork.Repository<Patient>()
                    .FindIncludingAsync(
                        p => p.SSN == addFinancialAid.PatientSSN,
                        p => p.Program!
                    );

                var patient = patientResults.FirstOrDefault();

                if (patient == null)
                {
                    throw new ArgumentException($"Patient with SSN {addFinancialAid.PatientSSN} not found");
                }

                // 2. Validate Organization exists and fetch for navigation property
                var organization = await _unitOfWork.Repository<Organization>()
                    .FirstOrDefaultAsync(o => o.SSN == addFinancialAid.OrganizationSSN);

                if (organization == null)
                {
                    throw new ArgumentException($"Organization with SSN {addFinancialAid.OrganizationSSN} not found");
                }

                var id = Guid.NewGuid();

                var financialAid = new FinancialAid
                {
                    Id = id,
                    ApprovalStatus = ApprovalStatus.Approved,
                    percentage = addFinancialAid.percentage,
                    ApplicationDate = DateTime.UtcNow,
                    PatientSSN = addFinancialAid.PatientSSN,
                    OrganizationSSN = addFinancialAid.OrganizationSSN,
                    NationalID = addFinancialAid.NationalID,
                    Reason = addFinancialAid.Reason,

                    patient = patient,
                    organization = organization,
                };

                await _unitOfWork.Repository<FinancialAid>().AddAsync(financialAid);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("FinancialAid created successfully with ID: {Id}", id);

                return MapToGetFinancialAid(financialAid);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating FinancialAid");
                throw;
            }
        }

        public async Task<GetFinancialAid?> GetFinancialAidByIDAsync(Guid id)
        {
            try
            {
                var financialAidEntities = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(f => f.Id == id, FinancialAidIncludes);

                var financialAidEntity = financialAidEntities.FirstOrDefault();

                if (financialAidEntity == null)
                    return null;

                return MapToGetFinancialAid(financialAidEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FinancialAid with ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<GetFinancialAid>> GetAllFinancialAidsAsync()
        {
            try
            {
                var financialAidEntities = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(null, FinancialAidIncludes);

                return financialAidEntities
                    .Select(MapToGetFinancialAid)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all FinancialAids");
                throw;
            }
        }

        public async Task<(IEnumerable<GetFinancialAid> FinancialAids, int totalCount)> GetPagedFinancialAidsAsync(
            int pageNumber, int pageSize)
        {
            try
            {
                IQueryable<FinancialAid> query = _unitOfWork.Repository<FinancialAid>().GetQueryable();

                foreach (var include in FinancialAidIncludes)
                {
                    query = include(query);
                }

                var totalCount = await query.CountAsync();

                query = query.OrderByDescending(f => f.ApplicationDate);

                var financialAids = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var result = financialAids
                    .Select(MapToGetFinancialAid)
                    .ToList();

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged FinancialAids");
                throw;
            }
        }

        public async Task<GetFinancialAid> UpdateFinancialAidAsync(Guid id, UpdateFinancialAid updateFinancialAid)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var financialAidEntities = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(f => f.Id == id, FinancialAidIncludes);

                var financialAid = financialAidEntities.FirstOrDefault();

                if (financialAid == null)
                    throw new KeyNotFoundException($"FinancialAid with ID {id} not found");

                bool attemptingNonStatusUpdate = updateFinancialAid.percentage.HasValue ||
                                                updateFinancialAid.NationalID != null ||
                                                updateFinancialAid.Reason != null;

                if (attemptingNonStatusUpdate && financialAid.ApprovalStatus != ApprovalStatus.Pending)
                {
                    throw new InvalidOperationException(
                        $"Cannot modify details (percentage, NationalID, Reason) for financial aid with status: {financialAid.ApprovalStatus}. Only pending applications can be modified.");
                }

                // Apply updates (only modifiable when Pending)
                if (updateFinancialAid.percentage.HasValue)
                {
                    if (updateFinancialAid.percentage.Value < 0 || updateFinancialAid.percentage.Value > 100)
                    {
                        throw new ArgumentException("Percentage must be between 0 and 100");
                    }
                    financialAid.percentage = updateFinancialAid.percentage.Value;
                }

                if (updateFinancialAid.NationalID != null)
                {
                    financialAid.NationalID = updateFinancialAid.NationalID;
                }

                if (updateFinancialAid.Reason != null)
                {
                    financialAid.Reason = updateFinancialAid.Reason;
                }

                if (updateFinancialAid.ApprovalStatus.HasValue)
                {
                    financialAid.ApprovalStatus = updateFinancialAid.ApprovalStatus.Value;
                }

                await _unitOfWork.Repository<FinancialAid>().UpdateAsync(financialAid);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("FinancialAid updated successfully with ID: {Id}", id);

                return MapToGetFinancialAid(financialAid);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating FinancialAid with ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteFinancialAidAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var financialAid = await _unitOfWork.Repository<FinancialAid>()
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (financialAid == null)
                    return false;

                await _unitOfWork.Repository<FinancialAid>().DeleteAsync(financialAid);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("FinancialAid deleted successfully with ID: {Id}", id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting FinancialAid with ID: {Id}", id);
                throw;
            }
        }

        private GetFinancialAid MapToGetFinancialAid(FinancialAid financialAidEntity)
        {
            return new GetFinancialAid
            {
                Id = financialAidEntity.Id,
                ApprovalStatus = financialAidEntity.ApprovalStatus,
                percentage = financialAidEntity.percentage,
                ApplicationDate = financialAidEntity.ApplicationDate,

                PatientSSN = financialAidEntity.PatientSSN.GetValueOrDefault(),
                OrganizationSSN = financialAidEntity.OrganizationSSN.GetValueOrDefault(),

                PatientName = financialAidEntity.patient?.Name ?? "Unknown Patient",
                OrganizationName = financialAidEntity.organization?.Name ?? "Unknown Organization",

                ProgramId = financialAidEntity.patient?.ProgramId,
                ProgramName = financialAidEntity.patient?.Program?.Name ?? "Unknown Program",

                NationalID = financialAidEntity.NationalID ?? string.Empty,
                Reason = financialAidEntity.Reason ?? string.Empty
            };
        }

        public async Task<IEnumerable<GetFinancialAid>> GetFinancialAidsByPatientAsync(Guid patientSsn)
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(f => f.PatientSSN == patientSsn, FinancialAidIncludes);

                return financialAids
                    .Select(MapToGetFinancialAid)
                    .OrderByDescending(f => f.ApplicationDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial aids for patient: {PatientSSN}", patientSsn);
                throw;
            }
        }

        public async Task<IEnumerable<GetFinancialAid>> GetFinancialAidsByOrganizationAsync(Guid organizationSsn)
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(f => f.OrganizationSSN == organizationSsn, FinancialAidIncludes);

                return financialAids
                    .Select(MapToGetFinancialAid)
                    .OrderByDescending(f => f.ApplicationDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial aids for organization: {OrganizationSSN}", organizationSsn);
                throw;
            }
        }
        public async Task<IEnumerable<GetFinancialAid>> GetFinancialAidsBySpecificProgramAsync(Guid organizationSSN, int programId)
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(
                        f => f.patient!.ProgramOrganizationSSN == organizationSSN &&
                             f.patient.ProgramId == programId,
                        FinancialAidIncludes);

                return financialAids
                    .Select(MapToGetFinancialAid)
                    .OrderByDescending(f => f.ApplicationDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial aids by specific Program (Org SSN: {OrgSSN}, Program ID: {ProgramId})", organizationSSN, programId);
                throw;
            }
        }

        public async Task<IEnumerable<GetFinancialAid>> GetFinancialAidsByStatusAsync(ApprovalStatus status)
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(f => f.ApprovalStatus == status, FinancialAidIncludes);

                return financialAids
                    .Select(MapToGetFinancialAid)
                    .OrderByDescending(f => f.ApplicationDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial aids by status: {Status}", status);
                throw;
            }
        }

        public async Task<IEnumerable<GetFinancialAid>> GetPendingFinancialAidsAsync()
        {
            return await GetFinancialAidsByStatusAsync(ApprovalStatus.Pending);
        }

        public async Task<IEnumerable<GetFinancialAid>> GetFinancialAidsByPatientAndProgramAsync(
            Guid patientSSN,
            Guid programOrganizationSSN,
            int programId)
        {
            try
            {
                var financialAids = await _unitOfWork.Repository<FinancialAid>()
                    .GetWithAdvancedIncludesAsync(
                        f => f.PatientSSN == patientSSN &&
                             f.patient!.ProgramOrganizationSSN == programOrganizationSSN &&
                             f.patient.ProgramId == programId,
                        FinancialAidIncludes);

                return financialAids
                    .Select(MapToGetFinancialAid)
                    .OrderByDescending(f => f.ApplicationDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving financial aids for patient {PatientSSN} in program (Org SSN: {OrgSSN}, Program ID: {ProgramId})",
                    patientSSN, programOrganizationSSN, programId);
                throw;
            }
        }

    }
}