using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.PhysicalTherapyDTOs;
using AbleEaseCore.DTOs.ProgramDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
   public interface ITherapyService
    {
        Task<GetTherapy?> GetByIdAsync(Guid therapyId);
        Task<IEnumerable<GetTherapy>> GetAllAsync();

        // ======== CREATE =========
        Task<GetTherapy> CreateTherapyAsync(AddTherapy therapyDto);

        // ======== UPDATE =========
        Task<GetTherapy> UpdateTherapyAsync( UpdateTherapy therapyDto);

        // ======== DELETE =========
        Task<bool> DeleteTherapyAsync(Guid therapyId);

        // ======== EXTRA =========
        
        Task<IEnumerable<GetTherapy>> GetCenterUnJoinedTherapies(Guid CenterSSN);

        Task<IEnumerable<GetTherapy>> GetCenterJoinedTherapies(Guid centerSsn);

        Task<IEnumerable<GetTherapy>> GetPatientTherapies(Guid patientSSN);

    }
}
