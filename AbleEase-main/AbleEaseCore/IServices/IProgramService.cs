using AbleEaseCore.DTOs.ProgramDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IProgramService
    {
        // ======== GET =========
        Task<GetProgram?> GetByIdAsync(Guid organizationSsn, int programId);
        Task<IEnumerable<GetProgram>> GetAllAsync();
        Task<IEnumerable<GetProgram>> GetByOrganizationAsync(Guid organizationSsn);

        // ======== CREATE =========
        Task<GetProgram> CreateProgramAsync(Guid organizationSsn, AddProgram programDto);

        // ======== UPDATE =========
        Task<GetProgram> UpdateProgramAsync(Guid organizationSsn, int programId, UpdateProgram programDto);

        // ======== DELETE =========
        Task<bool> DeleteProgramAsync(Guid organizationSsn, int programId);

        // ======== EXTRA =========
        Task<IEnumerable<PatientSummary>?> GetPatientsForProgramAsync(Guid organizationSsn, int programId);

        Task<GetProgram> GetProgramWithPatientsAsync(Guid organizationSsn, int programId);

        Task<bool> RemovePatientFromProgramAsync(Guid organizationSsn, int programId, Guid patientSsn);

        Task<bool> AddPatientToProgramAsync(Guid organizationSsn, int programId, Guid patientSsn);


    }

}
