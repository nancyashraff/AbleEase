using AbleEaseCore.DTOs.RelativesDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class RelativeService : IRelativeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RelativeService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public RelativeService(IUnitOfWork unitOfWork, ILogger<RelativeService> logger, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<GetRelative> AddRelativeAsync(AddRelative addRelative)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var ssn = Guid.NewGuid();

                var relative = new Relative
                {
                    SSN = ssn,
                    Name = addRelative.Name,
                    Address = addRelative.Address,
                    ContactInfo = addRelative.ContactInfo,
                    Gender = addRelative.Gender,
                    BirthDate = addRelative.BirthDate
                };


                await _unitOfWork.Repository<Relative>().AddAsync(relative);

                var patientSsn = addRelative.PatientSSN;

                var patient = await _unitOfWork.Repository<Patient>()
                    .FirstOrDefaultAsync(p => p.SSN == patientSsn);

                if (patient == null)
                {
                    throw new KeyNotFoundException($"Patient with SSN {patientSsn} not found. Cannot link patient to new relative.");
                }

                patient.RelativeSSN = ssn;
                    
                await _unitOfWork.Repository<Patient>().UpdateAsync(patient);

                _logger.LogInformation("Patient with SSN: {PatientSSN} successfully linked to new Relative: {RelativeSSN}", patientSsn, ssn);
                

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Relative created successfully with SSN: {SSN}", ssn);

                return MapToGetRelative(relative, includePatient: true);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating Relative");
                throw;
            }
        }

        public async Task<GetRelative?> GetRelativeBySSNAsync(Guid ssn)
        {
            try
            {
                var relatives = await _unitOfWork.Repository<Relative>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => r.SSN == ssn,
                        includes: new Func<IQueryable<Relative>, IQueryable<Relative>>[]
                        {
                            q => q.Include(r => r.Patient)
                        }
                    );

                var relativeEntity = relatives.FirstOrDefault();

                if (relativeEntity == null)
                    return null;

                return MapToGetRelative(relativeEntity, includePatient: true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Relative with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<IEnumerable<GetRelative>> GetAllRelativesAsync()
        {
            try
            {
                var relativeEntities = await _unitOfWork.Repository<Relative>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Relative>, IQueryable<Relative>>[]
                        {
                            q => q.Include(r => r.Patient)
                        }
                    );

                return relativeEntities
                    .Select(r => MapToGetRelative(r, includePatient: true))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all Relatives");
                throw;
            }
        }

        public async Task<(IEnumerable<GetRelative> Relatives, int totalCount)> GetPagedRelativesAsync(
            int pageNumber, int pageSize)
        {
            try
            {
                var (relatives, totalCount) = await _unitOfWork.Repository<Relative>()
                    .GetPagedAsync(
                        pageNumber,
                        pageSize,
                        orderBy: q => q.OrderBy(r => r.Name)
                    );

                var ssns = relatives.Select(r => r.SSN).ToList();

                var fullRelatives = await _unitOfWork.Repository<Relative>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: r => ssns.Contains(r.SSN),
                        includes: new Func<IQueryable<Relative>, IQueryable<Relative>>[]
                        {
                            q => q.Include(r => r.Patient)
                        }
                    );

                var result = fullRelatives
                    .Select(r => MapToGetRelative(r, includePatient: true))
                    .ToList();

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged Relatives");
                throw;
            }
        }

        public async Task<GetRelative> UpdateRelativeAsync(Guid ssn, UpdateRelative updateRelative)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var relative = await _unitOfWork.Repository<Relative>()
                    .FirstOrDefaultAsync(r => r.SSN == ssn);

                if (relative == null)
                    throw new KeyNotFoundException($"Relative with SSN {ssn} not found");

                if (!string.IsNullOrWhiteSpace(updateRelative.Name))
                    relative.Name = updateRelative.Name;
                if (!string.IsNullOrWhiteSpace(updateRelative.Address))
                    relative.Address = updateRelative.Address;
                if (!string.IsNullOrWhiteSpace(updateRelative.ContactInfo))
                    relative.ContactInfo = updateRelative.ContactInfo;
                if (updateRelative.Gender.HasValue)
                    relative.Gender = updateRelative.Gender.Value;
                if (updateRelative.BirthDate.HasValue)
                    relative.BirthDate = updateRelative.BirthDate.Value;
                if(updateRelative.PatientSSN.HasValue)
                {
                    var patientSsn = updateRelative.PatientSSN;

                    var patient = await _unitOfWork.Repository<Patient>()
                        .FirstOrDefaultAsync(p => p.SSN == patientSsn);

                    if (patient == null)
                    {
                        throw new KeyNotFoundException($"Patient with SSN {patientSsn} not found. Cannot link patient to new relative.");
                    }

                    patient.RelativeSSN = ssn;

                    await _unitOfWork.Repository<Patient>().UpdateAsync(patient);

                    _logger.LogInformation("Patient with SSN: {PatientSSN} successfully linked to new Relative: {RelativeSSN}", patientSsn, ssn);

                }

                await _unitOfWork.Repository<Relative>().UpdateAsync(relative);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Relative updated successfully with SSN: {SSN}", ssn);

                var updatedRelativeDto = await GetRelativeBySSNAsync(ssn);

                if (updatedRelativeDto == null)
                {
                    throw new InvalidOperationException($"Failed to retrieve updated Relative with SSN: {ssn}");
                }

                return updatedRelativeDto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating Relative with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<bool> DeleteRelativeAsync(Guid ssn)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var relative = await _unitOfWork.Repository<Relative>()
                    .FirstOrDefaultAsync(r => r.SSN == ssn);

                if (relative == null)
                    return false;

                var hasPatient = await _unitOfWork.Repository<Patient>()
                    .ExistsAsync(p => p.RelativeSSN == ssn);

                if (hasPatient)
                {
                    throw new InvalidOperationException(
                        "Cannot delete relative with associated patient. Please remove or reassign the patient first.");
                }

                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RelativeSSN == ssn);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                await _unitOfWork.Repository<Relative>().DeleteAsync(relative);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Relative deleted successfully with SSN: {SSN}", ssn);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting Relative with SSN: {SSN}", ssn);
                throw;
            }
        }
        private GetRelative MapToGetRelative(Relative relativeEntity, bool includePatient = false)
        {
            var dto = new GetRelative
            {
                SSN = relativeEntity.SSN,
                Name = relativeEntity.Name ?? string.Empty,
                Address = relativeEntity.Address ?? string.Empty,
                ContactInfo = relativeEntity.ContactInfo ?? string.Empty,
                Gender = relativeEntity.Gender,
                BirthDate = relativeEntity.BirthDate
            };

            if (includePatient && relativeEntity.Patient != null)
            {
                dto.PatientSSN = relativeEntity.Patient.SSN;
                dto.PatientName = relativeEntity.Patient.Name;
            }

            return dto;
        }
    }
}
