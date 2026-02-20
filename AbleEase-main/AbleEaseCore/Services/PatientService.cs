using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.ProgramDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using AbleEaseInfrastructure.Identity;
using AbleEaseInfrastructure.Repositeries;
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
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PatientService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public PatientService(IUnitOfWork unitOfWork, ILogger<PatientService> logger, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userManager = userManager;
        }

        
        public async Task<GetPatient> AddPatientAsync(AddPatient addPatient)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var ssn = Guid.NewGuid();

                if (addPatient.RelativeSSN.HasValue)
                {
                    var relativeExists = await _unitOfWork.Repository<Relative>()
                        .ExistsAsync(r => r.SSN == addPatient.RelativeSSN.Value);

                    if (!relativeExists)
                    {
                        throw new ArgumentException($"Relative with SSN {addPatient.RelativeSSN} not found");
                    }
                }

                var patient = new Patient
                {
                    SSN = ssn,
                    Name = addPatient.Name,
                    Address = addPatient.Address,
                    ContactInfo = addPatient.ContactInfo,
                    Gender = addPatient.Gender,
                    BirthDate = addPatient.BirthDate,
                    RelativeSSN = addPatient.RelativeSSN
                };

                await _unitOfWork.Repository<Patient>().AddAsync(patient);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Patient created successfully with SSN: {SSN}", ssn);

                return await GetPatientBySSNAsync(ssn)
                    ?? throw new InvalidOperationException("Failed to retrieve created patient");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating patient");
                throw;
            }
        }

        public async Task<GetPatient?> GetPatientBySSNAsync(Guid ssn)
        {
            try
            {
                var patients = await _unitOfWork.Repository<Patient>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: p => p.SSN == ssn,
                        includes: new Func<IQueryable<Patient>, IQueryable<Patient>>[]
                        {
                            q => q.Include(p => p.Relative),
                            q => q.Include(p => p.Caregiver),
                            q => q.Include(p => p.Program)
                        }
                    );

                var patientEntity = patients.FirstOrDefault();

                if (patientEntity == null)
                    return null;

                return MapToGetPatient(patientEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving patient with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<IEnumerable<GetPatient>> GetAllPatientsAsync()
        {
            try
            {
                var patientEntities = await _unitOfWork.Repository<Patient>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: null, // Get all
                        includes: new Func<IQueryable<Patient>, IQueryable<Patient>>[]
                        {
                            q => q.Include(p => p.Relative),
                            q => q.Include(p => p.Caregiver),
                            q => q.Include(p => p.Program),
                        }
                    );

                return patientEntities
                    .Select(p => MapToGetPatient(p))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all patients");
                throw;
            }
        }

        public async Task<(IEnumerable<GetPatient> patients, int totalCount)> GetPagedPatientsAsync(
            int pageNumber, int pageSize)
        {
            try
            {
                var (patients, totalCount) = await _unitOfWork.Repository<Patient>()
                    .GetPagedAsync(
                        pageNumber,
                        pageSize,
                        orderBy: q => q.OrderByDescending(p => p.BirthDate)
                    );

                var ssns = patients.Select(p => p.SSN).ToList();

                var fullPatients = await _unitOfWork.Repository<Patient>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: p => ssns.Contains(p.SSN),
                        includes: new Func<IQueryable<Patient>, IQueryable<Patient>>[]
                        {
                            q => q.Include(p => p.Relative),
                            q => q.Include(p => p.Caregiver),
                            q => q.Include(p => p.Program)
                        }
                    );

                var result = fullPatients
                    .Select(p => MapToGetPatient(p))
                    .ToList();

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged patients");
                throw;
            }
        }

        public async Task<GetPatient> UpdatePatientAsync(Guid ssn, UpdatePatient updatePatient)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patient = await _unitOfWork.Repository<Patient>()
                    .FirstOrDefaultAsync(p => p.SSN == ssn);

                if (patient == null)
                    throw new KeyNotFoundException($"Patient with SSN {ssn} not found");

                if (updatePatient.RelativeSSN.HasValue)
                {
                    var relativeExists = await _unitOfWork.Repository<Relative>()
                        .ExistsAsync(r => r.SSN == updatePatient.RelativeSSN.Value);
                    if (!relativeExists)
                        throw new ArgumentException($"Relative with SSN {updatePatient.RelativeSSN} not found");
                }

                if (updatePatient.CaregiverSSN.HasValue)
                {
                    var caregiverExists = await _unitOfWork.Repository<Caregiver>()
                        .ExistsAsync(c => c.SSN == updatePatient.CaregiverSSN.Value);
                    if (!caregiverExists)
                        throw new ArgumentException($"Caregiver with SSN {updatePatient.CaregiverSSN} not found");
                }

                if (updatePatient.ProgramOrganizationSSN.HasValue && updatePatient.ProgramId.HasValue)
                {
                    var programExists = await _unitOfWork.Repository<Program>()
                        .ExistsAsync(p => p.OrganizationSSN == updatePatient.ProgramOrganizationSSN.Value
                                       && p.Id == updatePatient.ProgramId.Value);
                    if (!programExists)
                        throw new ArgumentException("Program organization SSN or Program ID is invalid.");
                }
                else if (updatePatient.ProgramOrganizationSSN.HasValue != updatePatient.ProgramId.HasValue)
                {
                    throw new ArgumentException("Both ProgramOrganizationSSN and ProgramId must be provided together.");
                }

                if (!string.IsNullOrWhiteSpace(updatePatient.Name))
                    patient.Name = updatePatient.Name;
                if (!string.IsNullOrWhiteSpace(updatePatient.Address))
                    patient.Address = updatePatient.Address;
                if (!string.IsNullOrWhiteSpace(updatePatient.ContactInfo))
                    patient.ContactInfo = updatePatient.ContactInfo;
                if (updatePatient.Gender.HasValue)
                    patient.Gender = updatePatient.Gender.Value;
                if (updatePatient.BirthDate.HasValue)
                    patient.BirthDate = updatePatient.BirthDate.Value;

                patient.RelativeSSN = updatePatient.RelativeSSN;
                patient.CaregiverSSN = updatePatient.CaregiverSSN;
                patient.ProgramOrganizationSSN = updatePatient.ProgramOrganizationSSN;
                patient.ProgramId = updatePatient.ProgramId;

                await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Patient updated successfully with SSN: {SSN}", ssn);

                var updatedPatientDto = await GetPatientBySSNAsync(ssn);

                if (updatedPatientDto == null)
                {
                    throw new InvalidOperationException($"Failed to retrieve updated patient with SSN: {ssn}");
                }

                return updatedPatientDto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating patient with SSN: {SSN}", ssn);
                throw;
            }
        }

        public async Task<bool> DeletePatientAsync(Guid ssn)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patient = await _unitOfWork.Repository<Patient>()
                    .FirstOrDefaultAsync(p => p.SSN == ssn);

                if (patient == null)
                    return false;

                await _unitOfWork.Repository<Patient>().DeleteAsync(patient);

                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PatientSSN == ssn);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Patient deleted successfully with SSN: {SSN}", ssn);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting patient with SSN: {SSN}", ssn);
                throw;
            }
        }
        private GetPatient MapToGetPatient(Patient patientEntity)
        {
            var dto = new GetPatient
            {
                SSN = patientEntity.SSN,
                Name = patientEntity.Name,
                Address = patientEntity.Address,
                ContactInfo = patientEntity.ContactInfo,
                Gender = patientEntity.Gender,
                BirthDate = patientEntity.BirthDate,

                RelativeSSN = patientEntity.RelativeSSN,
                RelativeName = patientEntity.Relative?.Name,

                CaregiverSSN = patientEntity.CaregiverSSN,
                CaregiverName = patientEntity.Caregiver?.Name,

                ProgramOrganizationSSN = patientEntity.ProgramOrganizationSSN,
                ProgramId = patientEntity.ProgramId,
                ProgramName = patientEntity.Program?.Name
            };

            return dto;
        }



        public async Task<IEnumerable<ComprehensivePatientSummary>> GetComprehensivePatientSummaryAsync()
        {
            try
            {
                string sqlQuery = "EXEC dbo.GetComprehensivePatientSummary";

                var results = await _unitOfWork.Repository<Patient>()
                    .ExecuteRawSql<ComprehensivePatientSummary>(sqlQuery);

                return results.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing stored procedure GetComprehensivePatientSummary");
                throw;
            }
        }

        public async Task<GetProgram?> GetProgramByPatientSSNAsync(Guid patientSSN)
        {
            try
            {
                var patient = await _unitOfWork.Repository<Patient>()
                    .GetWithAdvancedIncludesAsync(
                        predicate: p => p.SSN == patientSSN,
                        includes: new Func<IQueryable<Patient>, IQueryable<Patient>>[]
                        {
                    q => q.Include(p => p.Program)
                        }
                    );

                var patientEntity = patient.FirstOrDefault();

                if (patientEntity == null)
                {
                    _logger.LogWarning("Patient with SSN {SSN} not found", patientSSN);
                    return null;
                }

                if (patientEntity.Program == null)
                {
                    _logger.LogInformation("Patient with SSN {SSN} has no associated program", patientSSN);
                    return null;
                }

                return new GetProgram
                {
                    OrganizationSSN = patientEntity.Program.OrganizationSSN,
                    Id = patientEntity.Program.Id,
                    Name = patientEntity.Program.Name,
                    StartDate = patientEntity.Program.startDate,
                    EndDate = patientEntity.Program.endDate,
                    Status = patientEntity.Program.status,
                    Price = patientEntity.Program.price,
                    ImageUrl = patientEntity.Program.ImageUrl,
                    Location = patientEntity.Program.Location
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving program for patient with SSN: {SSN}", patientSSN);
                throw;
            }
        }

        public async Task<IEnumerable<PatientUsername>> GetPatientsWithUsernames()
        {
            var patients = await _userManager.Users.Where(u => u.PatientSSN != null).ToListAsync();

            var GetPatients = new List<PatientUsername>();

            foreach (var _patient in patients)

            {
                GetPatients.Add(new PatientUsername
                {
                    name = _patient.Name,
                    username = _patient.UserName,
                    ssn = _patient.PatientSSN

                });
            }

            return GetPatients;

        }

        public async Task<IEnumerable<PatientUsername>> GetPatientsWithUsernamesToSignRelative()
        {
            var patients = await _userManager.Users.Where(u => (u.PatientSSN != null )).ToListAsync();

            var GetPatients = new List<PatientUsername>();
            var realPatients = await  _unitOfWork.Repository<Patient>().FindAsync(p => p.RelativeSSN == null);
            


            

            foreach (var _patient in patients)

            {
                if(realPatients.Any(p => p.SSN == _patient.PatientSSN))

                GetPatients.Add(new PatientUsername
                {
                    name = _patient.Name,
                    username = _patient.UserName,
                    ssn = _patient.PatientSSN

                });
            }

            return GetPatients;

        }
        public async Task<IEnumerable<PatientUsername>> GetPatientsWithUsernamesForOrganizations(Guid organizationSsn)
        {
            try
            {
                _logger.LogInformation("Filtering patients for Org: {OrgSSN}, Caregiver: {CgSSN}",
                    organizationSsn );

                var patientsRepo = _unitOfWork.Repository<Patient>();

                // Filter by BOTH organization AND caregiver (no else branch)
                var filteredPatients = await patientsRepo
                    .FindAsync(p => p.ProgramOrganizationSSN == organizationSsn
                                 );

                var patientList = filteredPatients.ToList();
                _logger.LogInformation("Found {Count} patients for org {OrgSSN} and caregiver {CgSSN}",
                    patientList.Count, organizationSsn );

                var patientSSNs = patientList.Select(p => p.SSN).ToList();

                if (!patientSSNs.Any())
                {
                    _logger.LogWarning("No patients found for organization {OrgSSN} and caregiver {CgSSN}",
                        organizationSsn);
                    return new List<PatientUsername>();
                }

                // Get corresponding users
                var users = await _userManager.Users
                    .Where(u => u.PatientSSN != null && patientSSNs.Contains(u.PatientSSN.Value))
                    .ToListAsync();

                _logger.LogInformation("Found {Count} users with accounts", users.Count);

                // Map to result
                var result = users.Select(user => new PatientUsername
                {
                    name = user.Name,
                    username = user.UserName,
                    ssn = user.PatientSSN
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving patients for organization {OrgSSN} and caregiver {CgSSN}.",
                    organizationSsn);
                throw;
            }
        }

    }
}