using AbleEaseCore.DTOs.CaregiverDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface ICaregiverService
    {
        Task<GetCaregiver> AddCaregiverAsync(AddCaregiver addCaregiver);
        Task<GetCaregiver?> GetCaregiverBySSNAsync(Guid ssn, bool includeDetails = false);
        Task<IEnumerable<GetCaregiver>> GetAllCaregiversAsync();
        Task<GetCaregiver> UpdateCaregiverAsync(Guid ssn, UpdateCaregiver updateCaregiver);
        Task<bool> DeleteCaregiverAsync(Guid ssn);
        Task<(IEnumerable<GetCaregiver> Caregivers, int totalCount)> GetPagedCaregiversAsync(
            int pageNumber, int pageSize);
        Task<IEnumerable<GetCaregiver>> GetCaregiversByOrganizationAsync(Guid organizationSSN);
        Task<IEnumerable<GetCaregiver>> GetCaregiversWithoutOrganizationAsync();
        Task<bool> AssignCaregiverToOrganizationAsync(Guid caregiverSSN, Guid organizationSSN);
        Task<bool> RemoveCaregiverFromOrganizationAsync(Guid caregiverSSN);

        Task<bool> AssignPatientsAsync(Guid caregiverSSN, List<Guid> patientSSNs);
        Task<bool> UnassignPatientAsync(Guid caregiverSSN, Guid patientSSN);
        Task<bool> UnassignAllPatientsAsync(Guid caregiverSSN);
        Task<IEnumerable<GetCaregiver>> GetCaregiversWithPatientsAsync();

        Task<IEnumerable<GetCaregiver>> GetCaregiversByOrganizationSpAsync(Guid organizationSsn);
    }
}
