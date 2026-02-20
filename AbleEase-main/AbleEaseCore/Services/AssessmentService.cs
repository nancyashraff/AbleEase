using AbleEaseCore.DTOs.AssessmentsDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AssessmentService> _logger;

        private readonly Func<IQueryable<Assessment>, IQueryable<Assessment>>[] AssessmentIncludes = new Func<IQueryable<Assessment>, IQueryable<Assessment>>[]
        {
            q => q.Include(a => a.program!).ThenInclude(p => p.organization!)
        };

        private readonly Func<IQueryable<AssessmentPatient>, IQueryable<AssessmentPatient>>[] AssessmentPatientIncludes = new Func<IQueryable<AssessmentPatient>, IQueryable<AssessmentPatient>>[]
        {
            q => q.Include(ap => ap.patient!),
            q => q.Include(ap => ap.Assessment!)
        };

        public AssessmentService(IUnitOfWork unitOfWork, ILogger<AssessmentService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<GetAssessment> AddAssessmentAsync(AddAssessment addAssessment)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var program = await _unitOfWork.Repository<Program>().FirstOrDefaultAsync(p =>
                    p.OrganizationSSN == addAssessment.ProgramOrganizationSSN &&
                    p.Id == addAssessment.ProgramId);

                if (program == null)
                {
                    throw new ArgumentException($"Program with OrgSSN {addAssessment.ProgramOrganizationSSN} and ID {addAssessment.ProgramId} not found.");
                }

                var maxId = await _unitOfWork.Repository<Assessment>()
                    .GetQueryable()
                    .Where(a => a.ProgramOrganizationSSN == addAssessment.ProgramOrganizationSSN && a.ProgramId == addAssessment.ProgramId)
                    .Select(a => (int?)a.Id)
                    .MaxAsync() ?? 0;

                int nextAssessmentId = maxId + 1;

                var assessment = new Assessment
                {
                    ProgramOrganizationSSN = addAssessment.ProgramOrganizationSSN,
                    ProgramId = addAssessment.ProgramId,
                    Id = nextAssessmentId,
                    Title = addAssessment.Title,

                    program = program
                };

                await _unitOfWork.Repository<Assessment>().AddAsync(assessment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Assessment created successfully with ID: ({OrgSSN}, {ProgramId}, {AssessmentId})",
                    assessment.ProgramOrganizationSSN, assessment.ProgramId, assessment.Id);

                return MapToGetAssessment(assessment);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating Assessment.");
                throw;
            }
        }

        public async Task<GetAssessment?> GetAssessmentByIdAsync(Guid programOrganizationSSN, int programId, int assessmentId)
        {
            //try
            //{
            //    var assessmentEntities = await _unitOfWork.Repository<Assessment>()
            //        .GetWithAdvancedIncludesAsync(a =>
            //            a.ProgramOrganizationSSN == programOrganizationSSN &&
            //            a.ProgramId == programId &&
            //            a.Id == assessmentId,
            //            AssessmentIncludes);

            //    var assessmentEntity = assessmentEntities.FirstOrDefault();

            //    return assessmentEntity == null ? null : MapToGetAssessment(assessmentEntity);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error retrieving Assessment: ({OrgSSN}, {ProgramId}, {AssessmentId})",
            //        programOrganizationSSN, programId, assessmentId);
            //    throw;
            //}

            try
            {
                string sqlQuery = "EXEC dbo.GetAssessmentByIds @OrgSSN, @ProgramId, @AssessmentId";

                var parameters = new[]
                {
                    new SqlParameter("@OrgSSN", programOrganizationSSN),
                    new SqlParameter("@ProgramId", programId),
                    new SqlParameter("@AssessmentId", assessmentId)
                };

                // Execute the raw SQL command, mapping the result directly to the GetAssessment DTO.
                // We use the Assessment repository as the base for raw SQL execution.
                var results = await _unitOfWork.Repository<Assessment>().ExecuteRawSql<GetAssessment>(sqlQuery, parameters);

                // Return the first result, or null if no results are returned.
                return results.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing stored procedure GetAssessmentByIds for Org: {Org}, Program: {Prog}, Assessment: {Ass}", programOrganizationSSN, programId, assessmentId);
                throw;
            }
        }

        public async Task<IEnumerable<GetAssessment>> GetAssessmentsByProgramAsync(Guid programOrganizationSSN, int programId)
        {
            try
            {
                var assessments = await _unitOfWork.Repository<Assessment>()
                    .GetWithAdvancedIncludesAsync(a =>
                        a.ProgramOrganizationSSN == programOrganizationSSN &&
                        a.ProgramId == programId,
                        AssessmentIncludes);

                return assessments.Select(MapToGetAssessment).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Assessments for Program: ({OrgSSN}, {ProgramId})",
                    programOrganizationSSN, programId);
                throw;
            }
        }

        public async Task<IEnumerable<GetAssessment>> GetAllAssessmentsAsync()
        {
            try
            {
                var assessments = await _unitOfWork.Repository<Assessment>()
                    .GetWithAdvancedIncludesAsync(null, AssessmentIncludes);

                return assessments.Select(MapToGetAssessment).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all Assessments.");
                throw;
            }
        }

        public async Task<GetAssessment> UpdateAssessmentAsync(Guid programOrganizationSSN, int programId, int assessmentId, UpdateAssessment updateAssessment)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var assessmentEntities = await _unitOfWork.Repository<Assessment>()
                    .GetWithAdvancedIncludesAsync(a =>
                        a.ProgramOrganizationSSN == programOrganizationSSN &&
                        a.ProgramId == programId &&
                        a.Id == assessmentId,
                        AssessmentIncludes);

                var assessment = assessmentEntities.FirstOrDefault();

                if (assessment == null)
                    throw new KeyNotFoundException($"Assessment ({programOrganizationSSN}, {programId}, {assessmentId}) not found.");

                if (updateAssessment.Title != null)
                {
                    assessment.Title = updateAssessment.Title;
                }


                await _unitOfWork.Repository<Assessment>().UpdateAsync(assessment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Assessment updated successfully: ({OrgSSN}, {ProgramId}, {AssessmentId})",
                    programOrganizationSSN, programId, assessmentId);

                return MapToGetAssessment(assessment);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating Assessment: ({OrgSSSN}, {ProgramId}, {AssessmentId})",
                    programOrganizationSSN, programId, assessmentId);
                throw;
            }
        }

        public async Task<bool> DeleteAssessmentAsync(Guid programOrganizationSSN, int programId, int assessmentId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var assessment = await _unitOfWork.Repository<Assessment>().FirstOrDefaultAsync(a =>
                    a.ProgramOrganizationSSN == programOrganizationSSN &&
                    a.ProgramId == programId &&
                    a.Id == assessmentId);

                if (assessment == null)
                    return false;

                await _unitOfWork.Repository<Assessment>().DeleteAsync(assessment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Assessment deleted successfully: ({OrgSSN}, {ProgramId}, {AssessmentId})",
                    programOrganizationSSN, programId, assessmentId);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting Assessment: ({OrgSSN}, {ProgramId}, {AssessmentId})",
                    programOrganizationSSN, programId, assessmentId);
                throw;
            }
        }

        public async Task<GetAssessmentPatient> AddAssessmentPatientAsync(AddAssessmentPatient addAssessmentPatient)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var patient = await _unitOfWork.Repository<Patient>().FirstOrDefaultAsync(p =>
                    p.SSN == addAssessmentPatient.PatientSSN);
                if (patient == null)
                {
                    throw new ArgumentException($"Patient with SSN {addAssessmentPatient.PatientSSN} not found.");
                }

                var assessment = await _unitOfWork.Repository<Assessment>().FirstOrDefaultAsync(a =>
                    a.ProgramOrganizationSSN == addAssessmentPatient.AssessmentProgramOrganizationSSN &&
                    a.ProgramId == addAssessmentPatient.AssessmentProgramId &&
                    a.Id == addAssessmentPatient.AssessmentId);

                if (assessment == null)
                {
                    throw new ArgumentException($"Assessment ({addAssessmentPatient.AssessmentProgramOrganizationSSN}, {addAssessmentPatient.AssessmentProgramId}, {addAssessmentPatient.AssessmentId}) not found.");
                }

                var existing = await _unitOfWork.Repository<AssessmentPatient>().FirstOrDefaultAsync(ap =>
                    ap.PatientSSN == addAssessmentPatient.PatientSSN &&
                    ap.AssessmentProgramOrganizationSSN == addAssessmentPatient.AssessmentProgramOrganizationSSN &&
                    ap.AssessmentProgramId == addAssessmentPatient.AssessmentProgramId &&
                    ap.AssessmentId == addAssessmentPatient.AssessmentId);

                if (existing != null)
                {
                    throw new InvalidOperationException("AssessmentPatient record already exists for this patient and assessment.");
                }

                var assessmentPatient = new AssessmentPatient
                {
                    PatientSSN = addAssessmentPatient.PatientSSN,
                    AssessmentProgramOrganizationSSN = addAssessmentPatient.AssessmentProgramOrganizationSSN,
                    AssessmentProgramId = addAssessmentPatient.AssessmentProgramId,
                    AssessmentId = addAssessmentPatient.AssessmentId,
                    Grade = addAssessmentPatient.Grade,
                    AssessmentDate = addAssessmentPatient.AssessmentDate,

                    patient = patient,
                    Assessment = assessment
                };

                await _unitOfWork.Repository<AssessmentPatient>().AddAsync(assessmentPatient);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return MapToGetAssessmentPatient(assessmentPatient);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating AssessmentPatient record.");
                throw;
            }
        }

        public async Task<GetAssessmentPatient?> GetAssessmentPatientByIdAsync(Guid patientSSN, Guid assessmentProgramOrganizationSSN, int assessmentProgramId, int assessmentId)
        {
            try
            {
                var assessmentPatientEntities = await _unitOfWork.Repository<AssessmentPatient>()
                    .GetWithAdvancedIncludesAsync(ap =>
                        ap.PatientSSN == patientSSN &&
                        ap.AssessmentProgramOrganizationSSN == assessmentProgramOrganizationSSN &&
                        ap.AssessmentProgramId == assessmentProgramId &&
                        ap.AssessmentId == assessmentId,
                        AssessmentPatientIncludes);

                var assessmentPatientEntity = assessmentPatientEntities.FirstOrDefault();

                return assessmentPatientEntity == null ? null : MapToGetAssessmentPatient(assessmentPatientEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AssessmentPatient record.");
                throw;
            }
        }

        public async Task<IEnumerable<GetAssessmentPatient>> GetAssessmentPatientsByPatientAsync(Guid patientSSN)
        {
            try
            {
                var assessmentPatients = await _unitOfWork.Repository<AssessmentPatient>()
                    .GetWithAdvancedIncludesAsync(ap => ap.PatientSSN == patientSSN, AssessmentPatientIncludes);

                return assessmentPatients
                    .Select(MapToGetAssessmentPatient)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AssessmentPatient records for patient: {PatientSSN}", patientSSN);
                throw;
            }
        }

        public async Task<IEnumerable<GetAssessmentPatient>> GetAssessmentPatientsByAssessmentAsync(Guid assessmentProgramOrganizationSSN, int assessmentProgramId, int assessmentId)
        {
            try
            {
                var assessmentPatients = await _unitOfWork.Repository<AssessmentPatient>()
                    .GetWithAdvancedIncludesAsync(ap =>
                        ap.AssessmentProgramOrganizationSSN == assessmentProgramOrganizationSSN &&
                        ap.AssessmentProgramId == assessmentProgramId &&
                        ap.AssessmentId == assessmentId,
                        AssessmentPatientIncludes);

                return assessmentPatients
                    .Select(MapToGetAssessmentPatient)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving AssessmentPatient records for assessment: ({OrgSSN}, {ProgramId}, {AssessmentId})",
                    assessmentProgramOrganizationSSN, assessmentProgramId, assessmentId);
                throw;
            }
        }

        public async Task<GetAssessmentPatient> UpdateAssessmentPatientAsync(Guid patientSSN, Guid assessmentProgramOrganizationSSN, int assessmentProgramId, int assessmentId, UpdateAssessmentPatient updateAssessmentPatient)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var assessmentPatientEntities = await _unitOfWork.Repository<AssessmentPatient>()
                    .GetWithAdvancedIncludesAsync(ap =>
                        ap.PatientSSN == patientSSN &&
                        ap.AssessmentProgramOrganizationSSN == assessmentProgramOrganizationSSN &&
                        ap.AssessmentProgramId == assessmentProgramId &&
                        ap.AssessmentId == assessmentId,
                        AssessmentPatientIncludes);

                var assessmentPatient = assessmentPatientEntities.FirstOrDefault();

                if (assessmentPatient == null)
                    throw new KeyNotFoundException("AssessmentPatient record not found.");

                if(updateAssessmentPatient.Grade.HasValue)
                    assessmentPatient.Grade = updateAssessmentPatient.Grade.Value;
                if(updateAssessmentPatient.AssessmentDate.HasValue)
                    assessmentPatient.AssessmentDate = updateAssessmentPatient.AssessmentDate.Value;


                await _unitOfWork.Repository<AssessmentPatient>().UpdateAsync(assessmentPatient);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return MapToGetAssessmentPatient(assessmentPatient);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating AssessmentPatient record.");
                throw;
            }
        }

        public async Task<bool> DeleteAssessmentPatientAsync(Guid patientSSN, Guid assessmentProgramOrganizationSSN, int assessmentProgramId, int assessmentId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var assessmentPatient = await _unitOfWork.Repository<AssessmentPatient>().FirstOrDefaultAsync(ap =>
                    ap.PatientSSN == patientSSN &&
                    ap.AssessmentProgramOrganizationSSN == assessmentProgramOrganizationSSN &&
                    ap.AssessmentProgramId == assessmentProgramId &&
                    ap.AssessmentId == assessmentId);

                if (assessmentPatient == null)
                    return false;

                await _unitOfWork.Repository<AssessmentPatient>().DeleteAsync(assessmentPatient);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting AssessmentPatient record.");
                throw;
            }
        }

        private GetAssessment MapToGetAssessment(Assessment assessment)
        {
            return new GetAssessment
            {
                ProgramOrganizationSSN = assessment.ProgramOrganizationSSN,
                ProgramId = assessment.ProgramId,
                Id = assessment.Id,
                Title = assessment.Title
            };
        }

        private GetAssessmentPatient MapToGetAssessmentPatient(AssessmentPatient assessmentPatient)
        {
            return new GetAssessmentPatient
            {
                PatientSSN = assessmentPatient.PatientSSN,
                AssessmentProgramOrganizationSSN = assessmentPatient.AssessmentProgramOrganizationSSN,
                AssessmentProgramId = assessmentPatient.AssessmentProgramId,
                AssessmentId = assessmentPatient.AssessmentId,
                Grade = assessmentPatient.Grade,
                AssessmentDate = assessmentPatient.AssessmentDate
            };
        }
    }
}