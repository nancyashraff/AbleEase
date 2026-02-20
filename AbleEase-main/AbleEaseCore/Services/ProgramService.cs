using AbleEaseCore.DTOs.AssessmentsDTOs;
using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.ProgramDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Exceptions;
using AbleEaseDomain.IRepositeries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static AbleEaseCore.DTOs.OrganiztaionDTOs.GetOrganization;

namespace AbleEaseCore.Services
{
    public class ProgramService : IProgramService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProgramService> _logger;
        private readonly IImageService _imageService;
        private readonly IAssessmentService _assessmentService;

        public ProgramService(IUnitOfWork unitOfWork, ILogger<ProgramService> logger, IImageService imageService, IAssessmentService assessmentService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _imageService = imageService;
            _assessmentService = assessmentService;
        }
        public async Task<GetProgram> CreateProgramAsync(Guid organizationSsn, AddProgram programDto)
        {


            _logger.LogInformation("AddProgramAsync started");

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                _logger.LogInformation("Transaction started");

                if (await _unitOfWork.Repository<Organization>().FirstOrDefaultAsync(o => o.SSN == organizationSsn) == null)
                    throw new Exception("Organization not found");

                var maxId = await _unitOfWork.Repository<Program>().CountAsync(p => p.OrganizationSSN == organizationSsn);


                string? imageUrl = null;

                if (programDto.Image != null)
                {
                    imageUrl = await _imageService.UploadAsync(programDto.Image);
                }
                var newProgram = new Program
                {
                    Id = maxId + 1,
                    OrganizationSSN = organizationSsn,
                    Name = programDto.Name,
                    startDate = programDto.StartDate,
                    endDate = programDto.EndDate,
                    status = programDto.Status,
                    price = programDto.Price,
                    ImageUrl = imageUrl,
                    Location = programDto.Location
                };
                _logger.LogInformation("Creating Program: {@Organization}", newProgram);
                

                var assessment = new Assessment
                {
                    ProgramOrganizationSSN = organizationSsn,
                    ProgramId = newProgram.Id,
                    Id = 1,
                    Title = $"{newProgram.Name} assessment"
,

                    program = newProgram
                };

                await _unitOfWork.Repository<Assessment>().AddAsync(assessment);

                await _unitOfWork.Repository<Program>().AddAsync(newProgram);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation($"Program created successfully with Organization SSN {newProgram.OrganizationSSN} and Id {newProgram.Id}");

                return await GetByIdAsync(newProgram.OrganizationSSN,newProgram.Id)
                    ?? throw new Exception("Error mapping created organization");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding program");
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogWarning("Transaction rolled back");
                throw;
            }

        }

        public async Task<bool> DeleteProgramAsync(Guid organizationSsn, int programId)
        {
            _logger.LogInformation("Deleting program OSSN: {OrganizationSSN} and ID {ProgramId}", organizationSsn, programId);

            var repo = _unitOfWork.Repository<Program>();

            // Fetch program with patients included
            var programs = await repo.FindIncludingAsync(
                p => p.OrganizationSSN == organizationSsn && p.Id == programId,
                p => p.patients
            );

            var program = programs.FirstOrDefault();

            if (program == null)
            {
                _logger.LogWarning("Delete failed: program {ProgramId} not found", programId);
                return false;
            }

            // Check if program has patients
            if (program.patients != null && program.patients.Any())
            {
                _logger.LogWarning(
                    "Cannot delete program {ProgramId} - it has {PatientCount} patient(s) enrolled",
                    programId, program.patients.Count);

                throw new ProgramHasPatientsException(
                    organizationSsn,
                    programId,
                    program.Name,
                    program.patients.Count
                );
            }

            // Delete image if exists
            if (program.ImageUrl != null)
            {
                await _imageService.DeleteAsync(program.ImageUrl);
            }

            await repo.DeleteAsync(program);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Program deleted successfully OSSN: {OrganizationSSN} and ID {ProgramId}", organizationSsn, programId);

            return true;
        }

        public async Task<IEnumerable<GetProgram>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all organizations");

            var list = await _unitOfWork.Repository<Program>().GetAllAsync();

            _logger.LogInformation("Total organizations retrieved: {Count}", list.Count());

            return list.Select(p => MapToDto(p));
        }

        public async Task<GetProgram?> GetByIdAsync(Guid organizationSsn, int programId)
        {
            _logger.LogInformation($"Fetching program with id {programId}");

            var org = await _unitOfWork.Repository<Program>()
                .FindIncludingAsync(p => p.OrganizationSSN == organizationSsn && p.Id == programId,p => p.patients );

            if (org == null)
            {
                _logger.LogWarning($"Program with Id {programId} not found");
                return null;
            }

            _logger.LogInformation($"program found: {org}");
            return MapToDto(org.FirstOrDefault()!, includeRelations: true);
        }

        public async Task<IEnumerable<GetProgram>?> GetByOrganizationAsync(Guid organizationSsn)
        {
            _logger.LogInformation($"Fetching programs of organization with SSN: {organizationSsn}");

            var programs = await _unitOfWork.Repository<Program>().FindAsync(p => p.OrganizationSSN == organizationSsn);

            if(programs == null || !programs.Any())
            {
                _logger.LogWarning($"Organization has no programs");
                return null;

            }


            _logger.LogInformation($"Total programs retrieved for organization {organizationSsn}: {programs.Count()}");
            return programs.Select(p => MapToDto(p));


        }

        public async Task<IEnumerable<PatientSummary>?> GetPatientsForProgramAsync(Guid organizationSsn, int programId)
        {
            _logger.LogInformation($"Fetching program with id {programId}");

            var org = await _unitOfWork.Repository<Program>()
                .FindIncludingAsync(p => p.OrganizationSSN == organizationSsn && p.Id == programId, p => p.patients);

            if (org == null)
            {
                _logger.LogWarning($"Program with Id {programId} not found");
                return null;
            }

            _logger.LogInformation($"program found: {org}");
            return MapToDto(org.FirstOrDefault()!, includeRelations: true).Patients;
        }

        public async Task<GetProgram?> GetProgramWithPatientsAsync(Guid organizationSsn, int programId)
        {
            _logger.LogInformation($"Fetching program with patients: {programId}");

            var list = await _unitOfWork.Repository<Program>()
                .GetWithAdvancedIncludesAsync(
                    p => p.OrganizationSSN == organizationSsn && p.Id == programId,
                    q => q.Include( p => p.patients)
                );

            var org = list.FirstOrDefault();

            if (org == null)
            {
                _logger.LogWarning($"Program {programId} not found with programs");
                return null;
            }

            _logger.LogInformation($"Program {programId} retrieved with {org.patients.Count} patients");

            return MapToDto(org, includeRelations: true);
        }

        public async Task<GetProgram> UpdateProgramAsync(Guid organizationSsn, int programId, UpdateProgram programDto)
        {
            _logger.LogInformation($"Updating program {programId}");

            var org = await _unitOfWork.Repository<Program>()
                .FirstOrDefaultAsync(p => p.OrganizationSSN == organizationSsn && p.Id == programId);



            if (org == null)
            {
                _logger.LogWarning($"Program {programId} not found for update");
                throw new Exception("Program not found");
            }

            _logger.LogInformation($"Original Program Data: {org}");

            string? imageUrl = null;

            if (programDto.Image != null)
            {
                if (org.ImageUrl != null)
                {
                    await _imageService.DeleteAsync(org.ImageUrl);
                }
                imageUrl = await _imageService.UploadAsync(programDto.Image);
            }


            org.Name = programDto.Name;
            org.endDate = programDto.EndDate;
            org.status = programDto.Status;
            org.price = programDto.Price;

            org.startDate = programDto.StartDate;
            org.ImageUrl = imageUrl;
            



            await _unitOfWork.Repository<Program>().UpdateAsync(org);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Program {programId} updated successfully");

            return MapToDto(org);
        }

        public async Task<bool> AddPatientToProgramAsync(Guid organizationSsn, int programId, Guid patientSsn)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var programsRepo = _unitOfWork.Repository<Program>();
                var patientsRepo = _unitOfWork.Repository<Patient>();
                var caregiversRepo = _unitOfWork.Repository<Caregiver>();
                var assessmentpatient = _unitOfWork.Repository<AssessmentPatient>();

                var conflictingProgram = await programsRepo
                    .FirstOrDefaultAsync(
                        p => p.Id != programId && p.patients.Any(pat => pat.SSN == patientSsn) && p.OrganizationSSN == organizationSsn
                    );

                if (conflictingProgram != null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogWarning($"Patient {patientSsn} is already enrolled in Program {conflictingProgram.Id}. Enrollment blocked for Program {programId}.");
                    throw new PatientAlreadyEnrolledException(conflictingProgram.Id, conflictingProgram.Name);
                }

                var programs = await programsRepo
                    .FindIncludingAsync(
                        p => p.OrganizationSSN == organizationSsn && p.Id == programId,
                        p => p.patients
                    );

                var prog = programs.FirstOrDefault();

                if (prog == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogWarning($"Program {programId} not found for enrollment.");
                    return false;
                }

                var patient = await patientsRepo
                    .FirstOrDefaultAsync(p => p.SSN == patientSsn);

                if (patient == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogWarning($"Patient {patientSsn} not found for enrollment.");
                    return false;
                }

                if (!prog.patients.Any(p => p.SSN == patientSsn))
                {
                    prog.patients.Add(patient);
                    await programsRepo.UpdateAsync(prog);
                    _logger.LogInformation("Patient {PatientSSN} enrolled in Program {ProgramId}.", patientSsn, programId);

                    var assessment = await _unitOfWork.Repository<Assessment>().FirstOrDefaultAsync(a =>
                    a.ProgramOrganizationSSN == organizationSsn &&
                    a.ProgramId == programId &&
                    a.Id == 1);

                    var patientassess = await _unitOfWork.Repository<Patient>().FirstOrDefaultAsync(p =>
                    p.SSN == patientSsn);


                    var assessmentP = new AssessmentPatient {
                        AssessmentId = 1,
                        AssessmentProgramId = programId,
                        AssessmentProgramOrganizationSSN = organizationSsn,
                        PatientSSN = patient.SSN,
                        Grade = 0,
                        AssessmentDate = DateTime.UtcNow,
                        Assessment = assessment,
                        patient = patientassess
                        
                    };

                    if (await assessmentpatient.FirstOrDefaultAsync(a => a.PatientSSN == patientSsn && a.AssessmentProgramId == programId && a.AssessmentProgramOrganizationSSN == organizationSsn
                    && a.AssessmentId == 1) == null)
                     {
                        await assessmentpatient.AddAsync(assessmentP);


                    }

                    
                }
                else
                {
                    _logger.LogInformation("Patient {PatientSSN} is already enrolled in Program {ProgramId}.", patientSsn, programId);
                }

                

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during enrollment");
                await _unitOfWork.RollbackTransactionAsync();

                if (ex is PatientAlreadyEnrolledException)
                    throw;

                return false;
            }
        }

        public async Task<bool> RemovePatientFromProgramAsync(Guid organizationSsn, int programId, Guid patientSsn)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                _logger.LogInformation($"Removing patient {patientSsn} from program {programId}");

                var programsRepo = _unitOfWork.Repository<Program>();
                var patientsRepo = _unitOfWork.Repository<Patient>();
                var assessmentpatient = _unitOfWork.Repository<AssessmentPatient>();

                var programs = await programsRepo
                    .FindIncludingAsync(
                        p => p.OrganizationSSN == organizationSsn && p.Id == programId,
                        p => p.patients
                    );

                var prog = programs.FirstOrDefault();

                if (prog == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogWarning($"Program {programId} not found for removal.");
                    return false;
                }

                var patientInProgram = prog.patients.FirstOrDefault(p => p.SSN == patientSsn);

                if (patientInProgram == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogWarning($"Patient {patientSsn} not found in Program {programId}.");
                    return false;
                }

                var patientEntity = await patientsRepo.FirstOrDefaultAsync(p => p.SSN == patientSsn);

                if (patientEntity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogError($"Patient entity with SSN {patientSsn} could not be loaded for caregiver removal.");
                    return false;
                }

                AssessmentPatient? assessmentpatientDelete = await assessmentpatient.FirstOrDefaultAsync(a => a.PatientSSN == patientSsn && a.AssessmentProgramId == programId && a.AssessmentProgramOrganizationSSN == organizationSsn
              && a.AssessmentId == 1);

                if (assessmentpatientDelete != null)
                {
                  await  assessmentpatient.DeleteAsync(assessmentpatientDelete);


                }

                prog.patients.Remove(patientInProgram);
                await programsRepo.UpdateAsync(prog);
                _logger.LogInformation($"Patient {patientSsn} relationship removed from Program {programId}.");

                if (patientEntity.CaregiverSSN.HasValue)
                {
                    patientEntity.CaregiverSSN = null;
                    await patientsRepo.UpdateAsync(patientEntity);
                    _logger.LogInformation($"Caregiver unassigned from Patient {patientSsn}.");
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation($"Successfully removed patient {patientSsn} from program {programId} and unassigned caregiver.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error removing patient {patientSsn} from program {programId} and unassigning caregiver.");
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogWarning("Transaction rolled back for patient removal.");
                return false;
            }
        }




        private GetProgram MapToDto(Program p, bool includeRelations = false)
        {
            var dto = new GetProgram
            {
                OrganizationSSN = p.OrganizationSSN,
                Id = p.Id,
                Name = p.Name,
                StartDate = p.startDate,
                EndDate = p.endDate,
                Status = p.status,
                Price = p.price,
                ImageUrl = p.ImageUrl,
                Location = p.Location
            };

            if (includeRelations)
            {
                dto.Patients = p.patients.Select(p => new PatientSummary
                {
                   Id  = p.SSN,
                   FullName = p.Name,
                   Phone = p.ContactInfo,
                   Age = DateTime.Now.Year - p.BirthDate.Year
                }).ToList();

              
            }

            return dto;
        }

    }
}
