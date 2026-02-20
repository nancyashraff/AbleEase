using AbleEaseCore.DTOs.MedicalInfoDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IMedicalInfoService
    {
        Task<GetMedicalInfo> AddMedicalInfoAsync(AddMedicalInfo addMedicalInfo);
        Task<GetMedicalInfo?> GetMedicalInfoByIdAsync(Guid patientSSN, int id);
        Task<IEnumerable<GetMedicalInfo>> GetAllMedicalInfosAsync();
        Task<IEnumerable<GetMedicalInfo>> GetMedicalInfosByPatientAsync(Guid patientSSN);
        Task<IEnumerable<GetMedicalInfo>> GetMedicalInfosByRelativeAsync(Guid relativeSSN);
        Task<GetMedicalInfo> UpdateMedicalInfoAsync(Guid patientSSN, int id, UpdateMedicalInfo updateMedicalInfo);
        Task<bool> DeleteMedicalInfoAsync(Guid patientSSN, int id);
        Task<(IEnumerable<GetMedicalInfo> MedicalInfos, int totalCount)> GetPagedMedicalInfosAsync(
            int pageNumber, int pageSize);
    }
}
