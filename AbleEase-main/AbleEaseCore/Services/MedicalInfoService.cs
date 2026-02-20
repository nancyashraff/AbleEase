using AbleEaseCore.DTOs.MedicalInfoDTOs;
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
    public class MedicalInfoService : IMedicalInfoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MedicalInfoService> _logger;

        public MedicalInfoService(IUnitOfWork unitOfWork, ILogger<MedicalInfoService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<GetMedicalInfo> AddMedicalInfoAsync(AddMedicalInfo addMedicalInfo)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patientExists = await _unitOfWork.Repository<Patient>()
                    .ExistsAsync(p => p.SSN == addMedicalInfo.PatientSSN);

                if (!patientExists)
                {
                    throw new ArgumentException($"Patient with SSN {addMedicalInfo.PatientSSN} not found");
                }

                var patient = await _unitOfWork.Repository<Patient>()
                    .FirstOrDefaultAsync(p => p.SSN == addMedicalInfo.PatientSSN);

                if (patient?.RelativeSSN != addMedicalInfo.RelativeSSN)
                {
                    throw new ArgumentException("The specified relative is not associated with this patient");
                }

                var existingMedicalInfos = await _unitOfWork.Repository<MedicalInfo>()
                    .FindAsync(m => m.PatientSSN == addMedicalInfo.PatientSSN);

                var nextId = existingMedicalInfos.Any()
                    ? existingMedicalInfos.Max(m => m.Id) + 1
                    : 1;

                var medicalInfo = new MedicalInfo
                {
                    PatientSSN = addMedicalInfo.PatientSSN,
                    Id = nextId,
                    DoctorName = addMedicalInfo.DoctorName,
                    Diagnosis = addMedicalInfo.Diagnosis,
                    TherapyDeatils = addMedicalInfo.TherapyDeatils,
                    startDate = addMedicalInfo.startDate,
                    endDate = addMedicalInfo.endDate,
                    RelativeSSN = addMedicalInfo.RelativeSSN
                };

                await _unitOfWork.Repository<MedicalInfo>().AddAsync(medicalInfo);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("MedicalInfo created successfully for Patient: {PatientSSN}, Id: {Id}",
                    addMedicalInfo.PatientSSN, nextId);

                return await GetMedicalInfoByIdAsync(addMedicalInfo.PatientSSN, nextId)
                    ?? throw new InvalidOperationException("Failed to retrieve created MedicalInfo");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating MedicalInfo");
                throw;
            }
        }

        public async Task<GetMedicalInfo?> GetMedicalInfoByIdAsync(Guid patientSSN, int id)
        {
            try
            {
                var medicalInfos = await _unitOfWork.Repository<MedicalInfo>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: m => m.PatientSSN == patientSSN && m.Id == id,
                        includes: new Func<IQueryable<MedicalInfo>, IQueryable<MedicalInfo>>[]
                        {
                            q => q.Include(m => m.Patient),
                            q => q.Include(m => m.Relative)
                        }
                    );

                var medicalInfoEntity = medicalInfos.FirstOrDefault();

                if (medicalInfoEntity == null)
                    return null;

                return MapToGetMedicalInfo(medicalInfoEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving MedicalInfo with PatientSSN: {PatientSSN}, Id: {Id}",
                    patientSSN, id);
                throw;
            }
        }

        public async Task<IEnumerable<GetMedicalInfo>> GetAllMedicalInfosAsync()
        {
            try
            {
                var medicalInfoEntities = await _unitOfWork.Repository<MedicalInfo>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<MedicalInfo>, IQueryable<MedicalInfo>>[]
                        {
                            q => q.Include(m => m.Patient),
                            q => q.Include(m => m.Relative)
                        }
                    );

                return medicalInfoEntities
                    .Select(MapToGetMedicalInfo)
                    .OrderByDescending(m => m.startDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all MedicalInfos");
                throw;
            }
        }

        public async Task<IEnumerable<GetMedicalInfo>> GetMedicalInfosByPatientAsync(Guid patientSSN)
        {
            try
            {
                var medicalInfoEntities = await _unitOfWork.Repository<MedicalInfo>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: m => m.PatientSSN == patientSSN,
                        includes: new Func<IQueryable<MedicalInfo>, IQueryable<MedicalInfo>>[]
                        {
                            q => q.Include(m => m.Patient),
                            q => q.Include(m => m.Relative)
                        }
                    );

                return medicalInfoEntities
                    .Select(MapToGetMedicalInfo)
                    .OrderByDescending(m => m.startDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving MedicalInfos for Patient: {PatientSSN}", patientSSN);
                throw;
            }
        }

        public async Task<IEnumerable<GetMedicalInfo>> GetMedicalInfosByRelativeAsync(Guid relativeSSN)
        {
            try
            {
                var medicalInfoEntities = await _unitOfWork.Repository<MedicalInfo>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: m => m.RelativeSSN == relativeSSN,
                        includes: new Func<IQueryable<MedicalInfo>, IQueryable<MedicalInfo>>[]
                        {
                            q => q.Include(m => m.Patient),
                            q => q.Include(m => m.Relative)
                        }
                    );

                return medicalInfoEntities
                    .Select(MapToGetMedicalInfo)
                    .OrderByDescending(m => m.startDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving MedicalInfos for Relative: {RelativeSSN}", relativeSSN);
                throw;
            }
        }

        public async Task<(IEnumerable<GetMedicalInfo> MedicalInfos, int totalCount)> GetPagedMedicalInfosAsync(
            int pageNumber, int pageSize)
        {
            try
            {
                // First get paged results
                var (medicalInfos, totalCount) = await _unitOfWork.Repository<MedicalInfo>()
                    .GetPagedAsync(
                        pageNumber,
                        pageSize,
                        orderBy: q => q.OrderByDescending(m => m.startDate)
                    );

                var keys = medicalInfos.Select(m => new { m.PatientSSN, m.Id }).ToList();

                var patientSSNs = keys.Select(k => k.PatientSSN).Distinct().ToList();
                var ids = keys.Select(k => k.Id).Distinct().ToList();

                var fullMedicalInfos = await _unitOfWork.Repository<MedicalInfo>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: m => patientSSNs.Contains(m.PatientSSN) &&
                                        ids.Contains(m.Id),
                        includes: new Func<IQueryable<MedicalInfo>, IQueryable<MedicalInfo>>[]
                        {
                            q => q.Include(m => m.Patient),
                            q => q.Include(m => m.Relative)
                        }
                    );


                var result = fullMedicalInfos
                    .Select(MapToGetMedicalInfo)
                    .OrderByDescending(m => m.startDate)
                    .ToList();

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged MedicalInfos");
                throw;
            }
        }

        public async Task<GetMedicalInfo> UpdateMedicalInfoAsync(
            Guid patientSSN, int id, UpdateMedicalInfo updateMedicalInfo)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var medicalInfo = await _unitOfWork.Repository<MedicalInfo>()
                    .FirstOrDefaultAsync(m => m.PatientSSN == patientSSN && m.Id == id);

                if (medicalInfo == null)
                    throw new KeyNotFoundException(
                        $"MedicalInfo with PatientSSN {patientSSN} and Id {id} not found");

                if (!string.IsNullOrWhiteSpace(updateMedicalInfo.DoctorName))
                    medicalInfo.DoctorName = updateMedicalInfo.DoctorName;

                if (!string.IsNullOrWhiteSpace(updateMedicalInfo.Diagnosis))
                    medicalInfo.Diagnosis = updateMedicalInfo.Diagnosis;

                if (!string.IsNullOrWhiteSpace(updateMedicalInfo.TherapyDeatils))
                    medicalInfo.TherapyDeatils = updateMedicalInfo.TherapyDeatils;

                if (updateMedicalInfo.startDate.HasValue)
                    medicalInfo.startDate = updateMedicalInfo.startDate.Value;

                if (updateMedicalInfo.endDate.HasValue)
                    medicalInfo.endDate = updateMedicalInfo.endDate.Value;
                if (updateMedicalInfo.RelativeSSN.HasValue)
                    medicalInfo.RelativeSSN = updateMedicalInfo.RelativeSSN.Value;

                await _unitOfWork.Repository<MedicalInfo>().UpdateAsync(medicalInfo);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("MedicalInfo updated successfully for Patient: {PatientSSN}, Id: {Id}",
                    patientSSN, id);

                var updatedMedicalInfoDto = await GetMedicalInfoByIdAsync(patientSSN, id);

                if (updatedMedicalInfoDto == null)
                {
                    throw new InvalidOperationException(
                        $"Failed to retrieve updated MedicalInfo with PatientSSN: {patientSSN}, Id: {id}");
                }

                return updatedMedicalInfoDto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating MedicalInfo with PatientSSN: {PatientSSN}, Id: {Id}",
                    patientSSN, id);
                throw;
            }
        }

        public async Task<bool> DeleteMedicalInfoAsync(Guid patientSSN, int id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var medicalInfo = await _unitOfWork.Repository<MedicalInfo>()
                    .FirstOrDefaultAsync(m => m.PatientSSN == patientSSN && m.Id == id);

                if (medicalInfo == null)
                    return false;

                await _unitOfWork.Repository<MedicalInfo>().DeleteAsync(medicalInfo);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("MedicalInfo deleted successfully for Patient: {PatientSSN}, Id: {Id}",
                    patientSSN, id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting MedicalInfo with PatientSSN: {PatientSSN}, Id: {Id}",
                    patientSSN, id);
                throw;
            }
        }

        private GetMedicalInfo MapToGetMedicalInfo(MedicalInfo medicalInfoEntity)
        {
            return new GetMedicalInfo
            {
                PatientSSN = medicalInfoEntity.PatientSSN,
                Id = medicalInfoEntity.Id,
                DoctorName = medicalInfoEntity.DoctorName,
                Diagnosis = medicalInfoEntity.Diagnosis,
                TherapyDeatils = medicalInfoEntity.TherapyDeatils,
                startDate = medicalInfoEntity.startDate,
                endDate = medicalInfoEntity.endDate,
                RelativeSSN = medicalInfoEntity.RelativeSSN,
                RelativeName = medicalInfoEntity.Relative?.Name,
                PatientName = medicalInfoEntity.Patient?.Name
            };
        }
    }
}
