using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    using AbleEaseCore.DTOs.PatientWorksDto;
    using AbleEaseCore.IServices;
    using AbleEaseDomain.Entities;
    using AbleEaseDomain.IRepositeries;
    using Microsoft.Extensions.Logging;

    public class PatientWorkService : IPatientWorkService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PatientWorkService> _logger;

        public PatientWorkService(IUnitOfWork uow, ILogger<PatientWorkService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task AddAsync(AddPatientWork dto)
        {
            _logger.LogInformation("Adding PatientWork: {@dto}", dto);

            var entity = new PatientWorksAtOrganization
            {
                PatientSSN = dto.PatientSSN,
                OrganizationSSN = dto.OrganizationSSN,
                jobTitle = dto.JobTitle,
                salary = dto.Salary,
                startDate = dto.StartDate
            };

            await _uow.Repository<PatientWorksAtOrganization>().AddAsync(entity);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("PatientWork added successfully");
        }

        public async Task<IEnumerable<GetPatientWork>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all PatientWork relationships");

            var result = await _uow
                .Repository<PatientWorksAtOrganization>()
                .GetAllIncludingAsync(
                    x => x.patient!,
                    x => x.organization!
                );
            List<GetPatientWork> resultList = new List<GetPatientWork>();

            foreach (var patient in result)
            {
                resultList.Add(new GetPatientWork
                {
                    OrganizationSSN = patient.OrganizationSSN,
                    PatientSSN = patient.PatientSSN,
                    OrganizationName = patient.organization!.Name,
                    Salary = patient.salary,
                    PatientName = patient.patient!.Name,
                    StartDate = patient.startDate,
                    JobTitle = patient.jobTitle

                });
            }

            return resultList;
        }

        public async Task<GetPatientWork> GetByPatientAsync(Guid patientSSN)
        {
            _logger.LogInformation("Fetching PatientWork by PatientSSN: {ssn}", patientSSN);

            var result =  await _uow.Repository<PatientWorksAtOrganization>()
                .FindIncludingAsync(
                    x => x.PatientSSN == patientSSN,
                    x => x.organization!,
                    x => x.patient!
                );

            if (result.First() != null) {
                var patient = result.First();

                return new GetPatientWork
                {
                    OrganizationSSN = patient.OrganizationSSN,
                    PatientSSN = patient.PatientSSN,
                    OrganizationName = patient.organization!.Name,
                    Salary = patient.salary,
                    PatientName = patient.patient!.Name,
                    StartDate = patient.startDate,
                    JobTitle = patient.jobTitle



                };
            }
            else
            {
                throw new KeyNotFoundException("patient ssn not found");
            }
        }

        public async Task DeleteAsync(Guid patientSSN, Guid organizationSSN)
        {
            _logger.LogWarning("Deleting PatientWork: PatientSSN={pssn}, OrgSSN={ossn}",
                patientSSN, organizationSSN);

            var entity = await _uow.Repository<PatientWorksAtOrganization>()
                .FirstOrDefaultAsync(x =>
                    x.PatientSSN == patientSSN &&
                    x.OrganizationSSN == organizationSSN);

            if (entity == null)
            {
                _logger.LogWarning("Relation not found for deletion.");
                return;
            }

            await _uow.Repository<PatientWorksAtOrganization>().DeleteAsync(entity);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Relation deleted successfully");
        }

        public async Task UpdateAsync(AddPatientWork dto)
        {
            _logger.LogInformation("Updating PatientWork: {@dto}", dto);

           

            var entity = await _uow.Repository<PatientWorksAtOrganization>()
              .FirstOrDefaultAsync(x =>
                  x.PatientSSN == dto.PatientSSN &&
                  x.OrganizationSSN == dto.OrganizationSSN);

            if (entity == null)
            {
                _logger.LogWarning("Relation not found for deletion.");
                throw new KeyNotFoundException("Relation not found for updating");
            }

           
          entity.  jobTitle = dto.JobTitle;
            entity. salary = dto.Salary;
            entity. startDate = dto.StartDate;
            

            await _uow.Repository<PatientWorksAtOrganization>().UpdateAsync(entity);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("PatientWork added successfully");
        }

        public async Task<IEnumerable<GetPatientWork>> GetPatientsByOrganizationAsync(Guid organizationSSN)
        {
            try
            {
                _logger.LogInformation("Fetching patients working at organization {Org}", organizationSSN);

                var result = await _uow.Repository<PatientWorksAtOrganization>()
                    .FindIncludingAsync(p => p.OrganizationSSN == organizationSSN,
                                   q => (q.patient!), q => (q.organization!));

                List<GetPatientWork> resultList = new List<GetPatientWork>();

                foreach (var patient in result)
                {
                    resultList.Add(new GetPatientWork
                    {
                        OrganizationSSN = patient.OrganizationSSN,
                        PatientSSN = patient.PatientSSN,
                        OrganizationName = patient.organization!.Name,
                        Salary = patient.salary,
                        PatientName = patient.patient!.Name,
                        StartDate = patient.startDate,
                        JobTitle = patient.jobTitle

                    });
                }

                return resultList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching patients for organization {Org}", organizationSSN);
                throw;
            }
        }
    }

}
