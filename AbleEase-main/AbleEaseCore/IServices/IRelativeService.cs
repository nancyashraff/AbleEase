using AbleEaseCore.DTOs.RelativesDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IRelativeService
    {
        Task<GetRelative> AddRelativeAsync(AddRelative addRelative);
        Task<GetRelative?> GetRelativeBySSNAsync(Guid ssn);
        Task<IEnumerable<GetRelative>> GetAllRelativesAsync();
        Task<GetRelative> UpdateRelativeAsync(Guid ssn, UpdateRelative updateRelative);
        Task<bool> DeleteRelativeAsync(Guid ssn);
        Task<(IEnumerable<GetRelative> Relatives, int totalCount)> GetPagedRelativesAsync(
            int pageNumber, int pageSize);
    }
}
