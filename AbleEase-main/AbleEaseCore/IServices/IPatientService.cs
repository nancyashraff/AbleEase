using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.ProgramDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IPatientService
    {
        Task<GetPatient> AddPatientAsync(AddPatient addPatient);
        Task<GetPatient?> GetPatientBySSNAsync(Guid ssn);
        Task<IEnumerable<GetPatient>> GetAllPatientsAsync();
        Task<GetPatient> UpdatePatientAsync(Guid ssn, UpdatePatient updatePatient);
        Task<bool> DeletePatientAsync(Guid ssn);
        Task<(IEnumerable<GetPatient> patients, int totalCount)> GetPagedPatientsAsync(int pageNumber, int pageSize);

        Task<IEnumerable<ComprehensivePatientSummary>> GetComprehensivePatientSummaryAsync();

        Task<GetProgram?> GetProgramByPatientSSNAsync(Guid patientSSN);

        Task<IEnumerable<PatientUsername>> GetPatientsWithUsernames();
        Task<IEnumerable<PatientUsername>> GetPatientsWithUsernamesToSignRelative();

        Task<IEnumerable<PatientUsername>> GetPatientsWithUsernamesForOrganizations(Guid organizationSsn);


    }
}
