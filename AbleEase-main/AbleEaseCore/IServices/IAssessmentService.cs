using AbleEaseCore.DTOs.AssessmentsDTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IAssessmentService
    {
        Task<GetAssessment> AddAssessmentAsync(AddAssessment dto);
        Task<GetAssessment?> GetAssessmentByIdAsync(Guid orgSsn, int programId, int assessmentId);
        Task<IEnumerable<GetAssessment>> GetAssessmentsByProgramAsync(Guid orgSsn, int programId);
        Task<IEnumerable<GetAssessment>> GetAllAssessmentsAsync();
        Task<GetAssessment> UpdateAssessmentAsync(Guid orgSsn, int programId, int assessmentId, UpdateAssessment dto);
        Task<bool> DeleteAssessmentAsync(Guid orgSsn, int programId, int assessmentId);
        Task<GetAssessmentPatient> AddAssessmentPatientAsync(AddAssessmentPatient dto);
        Task<GetAssessmentPatient?> GetAssessmentPatientByIdAsync(Guid patientSsn, Guid orgSsn, int programId, int assessmentId);
        Task<IEnumerable<GetAssessmentPatient>> GetAssessmentPatientsByPatientAsync(Guid patientSsn);
        Task<IEnumerable<GetAssessmentPatient>> GetAssessmentPatientsByAssessmentAsync(Guid orgSsn, int programId, int assessmentId);
        Task<GetAssessmentPatient> UpdateAssessmentPatientAsync(Guid patientSsn, Guid orgSsn, int programId, int assessmentId, UpdateAssessmentPatient dto);
        Task<bool> DeleteAssessmentPatientAsync(Guid patientSsn, Guid orgSsn, int programId, int assessmentId);

    }
}