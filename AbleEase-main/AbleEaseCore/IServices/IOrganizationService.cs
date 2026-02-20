using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PatientDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IOrganizationService
    {
        Task<GetOrganization> AddOrganizationAsync(AddOrganization dto);
        Task<GetOrganization?> GetOrganizationByIdAsync(Guid ssn);
        Task<IEnumerable<GetOrganization>> GetAllOrganizationsAsync();

        Task<(IEnumerable<GetOrganization> items, int totalCount)>
            GetPagedOrganizationsAsync(int pageNumber, int pageSize);

        Task<GetOrganization> UpdateOrganizationAsync(Guid ssn, UpdateOrganization dto);
        Task<IEnumerable<PatientUsername>> GetOrganizationsWithUsernames();

        Task<bool> DeleteOrganizationAsync(Guid ssn);

        Task<GetOrganization?> GetOrganizationWithProgramsAsync(Guid ssn);
        Task<GetOrganization?> GetOrganizationWithAllRelationsAsync(Guid ssn);
    }
}
