using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.PatientWorksDto;
using AbleEaseDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IPatientWorkService
    {
        Task AddAsync(AddPatientWork dto);
        Task<IEnumerable<GetPatientWork>> GetAllAsync();
        Task<GetPatientWork> GetByPatientAsync(Guid patientSSN);
        Task DeleteAsync(Guid patientSSN, Guid organizationSSN);

        Task<IEnumerable<GetPatientWork>> GetPatientsByOrganizationAsync(Guid organizationSSN);
           Task UpdateAsync(AddPatientWork dto);


    }

}
