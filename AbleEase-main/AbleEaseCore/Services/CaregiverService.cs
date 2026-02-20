using AbleEaseCore.DTOs.CaregiverDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using AbleEaseDomain.IRepositeries;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class CaregiverService : ICaregiverService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CaregiverService> _logger;
        private readonly IImageService _imageService;
        private readonly UserManager<ApplicationUser> _userManager;

        private record SpCaregiverResult
        {
            public Guid SSN { get; init; } // Read-only property (recommended for record)
            public string Name { get; init; } = string.Empty;
            public string Address { get; init; } = string.Empty;
            public string ContactInfo { get; init; } = string.Empty;
            public DateTime BirthDate { get; init; }
            public Guid OrganizationSSN { get; init; }
            public string OrganizationName { get; init; } = string.Empty;
            public int TotalPatients { get; init; }
            public int TotalReports { get; init; }
            public String? ImageUrl { get; init; }

            public string? Experience { get; init; }
        }

        public CaregiverService(IUnitOfWork unitOfWork, ILogger<CaregiverService> logger, IImageService imageService, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _imageService = imageService;
            _userManager = userManager;
        }

        public async Task<GetCaregiver> AddCaregiverAsync(AddCaregiver addCaregiver)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var organizationExists = await _unitOfWork.Repository<Organization>()
                    .ExistsAsync(o => o.SSN == addCaregiver.OrganizationSSN);

                if (!organizationExists)
                {
                    throw new ArgumentException(
                        $"Organization with SSN {addCaregiver.OrganizationSSN} not found");
                }

                if (addCaregiver.PatientSSNs != null && addCaregiver.PatientSSNs.Any())
                {
                    foreach (var patientSSN in addCaregiver.PatientSSNs)
                    {
                        var patientExists = await _unitOfWork.Repository<Patient>()
                            .ExistsAsync(p => p.SSN == patientSSN);

                        if (!patientExists)
                        {
                            throw new ArgumentException($"Patient with SSN {patientSSN} not found");
                        }
                    }
                }


                string? imageUrl = null;

                if (addCaregiver.Image != null)
                {
                    imageUrl = await _imageService.UploadAsync(addCaregiver.Image);
                }

                var ssn = Guid.NewGuid();

                var caregiver = new Caregiver
                {
                    SSN = ssn,
                    Name = addCaregiver.Name,
                    Address = addCaregiver.Address,
                    ContactInfo = addCaregiver.ContactInfo,
                    Gender = addCaregiver.Gender,
                    BirthDate = addCaregiver.BirthDate,
                    OrganizationSSN = addCaregiver.OrganizationSSN,
                    ImageUrl = imageUrl,
                    Experience = addCaregiver.Experience
                };

                await _unitOfWork.Repository<Caregiver>().AddAsync(caregiver);
                await _unitOfWork.SaveChangesAsync();

                if (addCaregiver.PatientSSNs != null && addCaregiver.PatientSSNs.Any())
                {
                    var patients = await _unitOfWork.Repository<Patient>()
                        .FindAsync(p => addCaregiver.PatientSSNs.Contains(p.SSN));

                    foreach (var patient in patients)
                    {
                        patient.CaregiverSSN = ssn;
                        await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
                    }

                    await _unitOfWork.SaveChangesAsync();
                }

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Caregiver created successfully with SSN: {SSN} and {PatientCount} patients assigned",
                    ssn, addCaregiver.PatientSSNs?.Count ?? 0);

                return await GetCaregiverBySSNAsync(ssn)
                    ?? throw new InvalidOperationException("Failed to retrieve created Caregiver");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating Caregiver");
                throw;
            }
        }

        public async Task<GetCaregiver?> GetCaregiverBySSNAsync(Guid ssn, bool includeDetails = false)
        {
            try
            {
                var caregivers = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: c => c.SSN == ssn,
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                            q => q.Include(c => c.organization),
                            q => q.Include(c => c.patients),
                            q => q.Include(c => c.reports)
                                    .ThenInclude(r => r.patient)
                        }
                    );

                var caregiverEntity = caregivers.FirstOrDefault();

                if (caregiverEntity == null)
                    return null;

                return MapToGetCaregiver(caregiverEntity, includeDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Caregiver with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<IEnumerable<GetCaregiver>> GetAllCaregiversAsync()
        {
            try
            {
                var caregiverEntities = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null,
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                            q => q.Include(c => c.organization),
                            q => q.Include(c => c.patients),
                            q => q.Include(c => c.reports)
                        }
                    );

                return caregiverEntities
                    .Select(c => MapToGetCaregiver(c, includeDetails: false))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all Caregivers");
                throw;
            }
        }

        public async Task<(IEnumerable<GetCaregiver> Caregivers, int totalCount)> GetPagedCaregiversAsync(
            int pageNumber, int pageSize)
        {
            try
            {
                var (caregivers, totalCount) = await _unitOfWork.Repository<Caregiver>()
                    .GetPagedAsync(
                        pageNumber,
                        pageSize,
                        orderBy: q => q.OrderBy(c => c.Name)
                    );

                var ssns = caregivers.Select(c => c.SSN).ToList();

                var fullCaregivers = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: c => ssns.Contains(c.SSN),
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                            q => q.Include(c => c.organization),
                            q => q.Include(c => c.patients),
                            q => q.Include(c => c.reports)
                        }
                    );

                var result = fullCaregivers
                    .Select(c => MapToGetCaregiver(c, includeDetails: false))
                    .ToList();

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged Caregivers");
                throw;
            }
        }

        public async Task<GetCaregiver> UpdateCaregiverAsync(Guid ssn, UpdateCaregiver updateCaregiver)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var caregiver = await _unitOfWork.Repository<Caregiver>()
                    .FirstOrDefaultAsync(c => c.SSN == ssn);

                if (caregiver == null)
                    throw new KeyNotFoundException($"Caregiver with SSN {ssn} not found");

                if (updateCaregiver.OrganizationSSN.HasValue)
                {
                    var organizationExists = await _unitOfWork.Repository<Organization>()
                        .ExistsAsync(o => o.SSN == updateCaregiver.OrganizationSSN.Value);

                    if (!organizationExists)
                    {
                        throw new ArgumentException(
                            $"Organization with SSN {updateCaregiver.OrganizationSSN} not found");
                    }
                }

                if (!string.IsNullOrWhiteSpace(updateCaregiver.Name))
                    caregiver.Name = updateCaregiver.Name;
                if (!string.IsNullOrWhiteSpace(updateCaregiver.Address))
                    caregiver.Address = updateCaregiver.Address;
                if (!string.IsNullOrWhiteSpace(updateCaregiver.ContactInfo))
                    caregiver.ContactInfo = updateCaregiver.ContactInfo;
                if (updateCaregiver.Gender.HasValue)
                    caregiver.Gender = updateCaregiver.Gender.Value;
                if (updateCaregiver.BirthDate.HasValue)
                    caregiver.BirthDate = updateCaregiver.BirthDate.Value;
                if (updateCaregiver.OrganizationSSN.HasValue)
                    caregiver.OrganizationSSN = updateCaregiver.OrganizationSSN;

                if (!string.IsNullOrWhiteSpace(updateCaregiver.Experience))
                    caregiver.Experience = updateCaregiver.Experience;





                string? imageUrl = null;

                if (updateCaregiver.Image != null)
                {
                    if (caregiver.ImageUrl != null)
                        await _imageService.DeleteAsync(caregiver.ImageUrl);
                    imageUrl = await _imageService.UploadAsync(updateCaregiver.Image);
                }
                caregiver.ImageUrl = imageUrl;

                await _unitOfWork.Repository<Caregiver>().UpdateAsync(caregiver);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Caregiver updated successfully with SSN: {SSN}", ssn);

                var updatedCaregiverDto = await GetCaregiverBySSNAsync(ssn);

                if (updatedCaregiverDto == null)
                {
                    throw new InvalidOperationException(
                        $"Failed to retrieve updated Caregiver with SSN: {ssn}");
                }

                return updatedCaregiverDto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating Caregiver with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<bool> DeleteCaregiverAsync(Guid ssn)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var caregiver = await _unitOfWork.Repository<Caregiver>()
                    .FirstOrDefaultAsync(c => c.SSN == ssn);

                if (caregiver == null)
                    return false;

                var patients = await _unitOfWork.Repository<Patient>()
                    .FindAsync(p => p.CaregiverSSN == ssn);

                if (patients.Any())
                {

                    throw new InvalidOperationException(
                        "Cannot delete caregiver with associated patients. Please remove or reassign the patients first.");
                }


               

                if (caregiver.ImageUrl != null)
                {
                    await _imageService.DeleteAsync(caregiver.ImageUrl);
                }


                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CaregiverSSN == ssn);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                await _unitOfWork.Repository<Caregiver>().DeleteAsync(caregiver);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Caregiver deleted successfully with SSN: {SSN}", ssn);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting Caregiver with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<IEnumerable<GetCaregiver>> GetCaregiversByOrganizationAsync(Guid organizationSSN)
        {
            try
            {
                var caregiverEntities = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: c => c.OrganizationSSN == organizationSSN,
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                            q => q.Include(c => c.organization),
                            q => q.Include(c => c.patients),
                            q => q.Include(c => c.reports)
                        }
                    );

                return caregiverEntities
                    .Select(c => MapToGetCaregiver(c, includeDetails: false))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving caregivers for organization: {OrganizationSSN}",
                    organizationSSN);
                throw;
            }
        }

        public async Task<IEnumerable<GetCaregiver>> GetCaregiversWithoutOrganizationAsync()
        {
            try
            {
                var caregiverEntities = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: c => c.OrganizationSSN == null,
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                            q => q.Include(c => c.patients),
                            q => q.Include(c => c.reports)
                        }
                    );

                return caregiverEntities
                    .Select(c => MapToGetCaregiver(c, includeDetails: false))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving caregivers without organization");
                throw;
            }
        }

        public async Task<bool> AssignCaregiverToOrganizationAsync(Guid caregiverSSN, Guid organizationSSN)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var caregivers = await _unitOfWork.Repository<Caregiver>()
                    .FindIncludingAsync(
                        c => c.SSN == caregiverSSN,
                        c => c.organization
                    );

                var caregiver = caregivers.FirstOrDefault();

                if (caregiver == null)
                {
                    throw new KeyNotFoundException($"Caregiver with SSN {caregiverSSN} not found");
                }

                // Check if caregiver is already assigned to an organization
                if (caregiver.OrganizationSSN.HasValue)
                {
                    // Check if trying to assign to the same organization
                    if (caregiver.OrganizationSSN.Value == organizationSSN)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        _logger.LogInformation(
                            "Caregiver {CaregiverSSN} is already assigned to organization {OrganizationSSN}",
                            caregiverSSN, organizationSSN);
                        return true; // Already assigned to this organization - success
                    }

                    // Caregiver is assigned to a different organization
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogWarning(
                        "Caregiver {CaregiverSSN} is already assigned to organization {CurrentOrgSSN}. Cannot assign to {NewOrgSSN}",
                        caregiverSSN, caregiver.OrganizationSSN.Value, organizationSSN);

                    throw new CaregiverAlreadyAssignedException(
                        caregiverSSN,
                        caregiver.Name,
                        caregiver.OrganizationSSN.Value,
                        caregiver.organization?.Name
                    );
                }

                // Verify target organization exists
                var organizationExists = await _unitOfWork.Repository<Organization>()
                    .ExistsAsync(o => o.SSN == organizationSSN);

                if (!organizationExists)
                {
                    throw new ArgumentException($"Organization with SSN {organizationSSN} not found");
                }

                // Assign caregiver to organization
                caregiver.OrganizationSSN = organizationSSN;
                await _unitOfWork.Repository<Caregiver>().UpdateAsync(caregiver);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation(
                    "Caregiver {CaregiverSSN} assigned to organization {OrganizationSSN}",
                    caregiverSSN, organizationSSN);

                return true;
            }
            catch (CaregiverAlreadyAssignedException)
            {
                // Re-throw custom exception to be caught by controller
                throw;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error assigning caregiver to organization");
                throw;
            }
        }

        public async Task<bool> RemoveCaregiverFromOrganizationAsync(Guid caregiverSSN)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var caregiver = await _unitOfWork.Repository<Caregiver>()
                    .FirstOrDefaultAsync(c => c.SSN == caregiverSSN);

                if (caregiver == null)
                    throw new KeyNotFoundException($"Caregiver with SSN {caregiverSSN} not found");

                caregiver.OrganizationSSN = null;

                await _unitOfWork.Repository<Caregiver>().UpdateAsync(caregiver);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Caregiver {CaregiverSSN} removed from organization", caregiverSSN);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error removing caregiver from organization");
                throw;
            }
        }
        private GetCaregiver MapToGetCaregiver(Caregiver caregiverEntity, bool includeDetails)
        {
            var dto = new GetCaregiver
            {
                SSN = caregiverEntity.SSN,
                Name = caregiverEntity.Name ?? string.Empty,
                Address = caregiverEntity.Address ?? string.Empty,
                ContactInfo = caregiverEntity.ContactInfo ?? string.Empty,
                Gender = caregiverEntity.Gender,
                BirthDate = caregiverEntity.BirthDate,
                OrganizationSSN = caregiverEntity.OrganizationSSN,
                OrganizationName = caregiverEntity.organization?.Name,
                TotalPatients = caregiverEntity.patients?.Count ?? 0,
                TotalReports = caregiverEntity.reports?.Count ?? 0,
                ImageUrl = caregiverEntity.ImageUrl,
                Experience = caregiverEntity.Experience
            };

            if (includeDetails)
            {
                dto.Patients = caregiverEntity.patients?
                    .Select(p => new PatientSummaryDTO
                    {
                        SSN = p.SSN,
                        Name = p.Name ?? string.Empty,
                        Gender = p.Gender
                    })
                    .ToList();

                dto.Reports = caregiverEntity.reports?
                    .Select(r => new ReportSummaryDTO
                    {
                        Id = r.Id,
                        Subject = r.Subject,
                        PatientSSN = r.PatientSSN,
                        PatientName = r.patient?.Name
                    })
                    .ToList();
            }

            return dto;
        }

        private GetCaregiver MapToGetCaregiver(SpCaregiverResult spResult, bool includeDetails)
        {
            var dto = new GetCaregiver
            {
                SSN = spResult.SSN,
                Name = spResult.Name,
                Address = spResult.Address,
                ContactInfo = spResult.ContactInfo,
                BirthDate = spResult.BirthDate,
                OrganizationSSN = spResult.OrganizationSSN,
                OrganizationName = spResult.OrganizationName,
                TotalPatients = spResult.TotalPatients,
                TotalReports = spResult.TotalReports,
                ImageUrl = spResult.ImageUrl,
                Experience = spResult.Experience
            };

            return dto;
        }


        public async Task<bool> AssignPatientsAsync(Guid caregiverSSN, List<Guid> patientSSNs)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var caregiver = await _unitOfWork.Repository<Caregiver>()
                    .FirstOrDefaultAsync(c => c.SSN == caregiverSSN);

                if (caregiver == null)
                    throw new KeyNotFoundException($"Caregiver with SSN {caregiverSSN} not found");

                foreach (var patientSSN in patientSSNs)
                {
                    var patientExists = await _unitOfWork.Repository<Patient>()
                        .ExistsAsync(p => p.SSN == patientSSN);

                    if (!patientExists)
                    {
                        throw new ArgumentException($"Patient with SSN {patientSSN} not found");
                    }
                }

                var patients = await _unitOfWork.Repository<Patient>()
                    .FindAsync(p => patientSSNs.Contains(p.SSN));

                foreach (var patient in patients)
                {
                    patient.CaregiverSSN = caregiverSSN;
                    await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Assigned {Count} patients to caregiver {CaregiverSSN}",
                    patientSSNs.Count, caregiverSSN);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error assigning patients to caregiver");
                throw;
            }
        }

        public async Task<bool> UnassignPatientAsync(Guid caregiverSSN, Guid patientSSN)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patient = await _unitOfWork.Repository<Patient>()
                    .FirstOrDefaultAsync(p => p.SSN == patientSSN && p.CaregiverSSN == caregiverSSN);

                if (patient == null)
                {
                    throw new KeyNotFoundException(
                        $"Patient with SSN {patientSSN} not found or not assigned to caregiver {caregiverSSN}");
                }

                patient.CaregiverSSN = null;
                await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Unassigned patient {PatientSSN} from caregiver {CaregiverSSN}",
                    patientSSN, caregiverSSN);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error unassigning patient from caregiver");
                throw;
            }
        }

        public async Task<bool> UnassignAllPatientsAsync(Guid caregiverSSN)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var caregiver = await _unitOfWork.Repository<Caregiver>()
                    .FirstOrDefaultAsync(c => c.SSN == caregiverSSN);

                if (caregiver == null)
                    throw new KeyNotFoundException($"Caregiver with SSN {caregiverSSN} not found");

                var patients = await _unitOfWork.Repository<Patient>()
                    .FindAsync(p => p.CaregiverSSN == caregiverSSN);

                foreach (var patient in patients)
                {
                    patient.CaregiverSSN = null;
                    await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Unassigned all patients from caregiver {CaregiverSSN}", caregiverSSN);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error unassigning all patients from caregiver");
                throw;
            }
        }

        public async Task<IEnumerable<GetCaregiver>> GetCaregiversWithPatientsAsync()
        {
            try
            {
                var caregiverEntities = await _unitOfWork.Repository<Caregiver>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: c => c.patients.Any(),
                        includes: new Func<IQueryable<Caregiver>, IQueryable<Caregiver>>[]
                        {
                    q => q.Include(c => c.organization),
                    q => q.Include(c => c.patients),
                    q => q.Include(c => c.reports)
                        }
                    );

                return caregiverEntities
                    .Select(c => MapToGetCaregiver(c, includeDetails: false))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving caregivers with patients");
                throw;
            }
        }

        public async Task<IEnumerable<GetCaregiver>> GetCaregiversByOrganizationSpAsync(Guid organizationSsn)
        {
            try
            {
                string sqlQuery = "EXEC dbo.GetCaregiversByOrganization @OrganizationSSN";

                var parameter = new SqlParameter("@OrganizationSSN", organizationSsn);
                var spResults = await _unitOfWork.Repository<Caregiver>()
                    .ExecuteRawSql<SpCaregiverResult>(sqlQuery, parameter);

                return spResults.Select(sp => MapToGetCaregiver(sp, includeDetails: false)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing stored procedure GetCaregiversByOrganization for Organization SSN: {SSN}", organizationSsn);
                throw;
            }
        }
    }
}