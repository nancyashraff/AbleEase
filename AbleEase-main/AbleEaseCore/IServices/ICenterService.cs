using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PhysiotherapyCenterDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface ICenterService
    {


        Task<GetCenter> AddCenterAsync(AddCenter dto);
        Task<GetCenter?> GetCenterByIdAsync(Guid ssn);
        Task<IEnumerable<GetCenter>> GetAllCentersAsync();

        // PAGINATED
        Task<(IEnumerable<GetCenter> items, int totalCount)>
            GetPagedCentersAsync(int pageNumber, int pageSize);

        // UPDATE
        Task<GetCenter> UpdateCenterAsync(Guid ssn, UpdateCenter dto);

        // DELETE
        Task<bool> DeleteCenterAsync(Guid ssn);

        // SPECIAL FUNCTIONS
        Task<GetCenter?> GetOrganizationWithUNJoinedTherapiesAsync(Guid ssn);
        Task<GetCenter?> GetOrganizationWithJoinedTherapiesAsync(Guid ssn);
    }
}
