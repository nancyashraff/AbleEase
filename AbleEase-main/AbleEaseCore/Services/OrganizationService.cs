using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AbleEaseCore.DTOs.OrganiztaionDTOs.GetOrganization;

namespace AbleEaseCore.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrganizationService> _logger;
        private readonly IImageService _imageService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrganizationService(IUnitOfWork unitOfWork, ILogger<OrganizationService> logger,IImageService imageService, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _imageService = imageService;
            _userManager = userManager;
        }



        public async Task<IEnumerable<PatientUsername>> GetOrganizationsWithUsernames()
        {
            var patients = await _userManager.Users.Where(u => u.OrganizationSSN != null).ToListAsync();

            var GetPatients = new List<PatientUsername>();

            foreach (var _patient in patients)

            {
                GetPatients.Add(new PatientUsername
                {
                    name = _patient.Name,
                    username = _patient.UserName,
                    ssn = _patient.OrganizationSSN

                });


            }

            return GetPatients;



        }

        // ======================================================
        // ADD
        // ======================================================
        public async Task<GetOrganization> AddOrganizationAsync(AddOrganization dto)
        {
            _logger.LogInformation("AddOrganizationAsync started");

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                _logger.LogInformation("Transaction started");


                string? imageUrl = null;

                if(dto.Image != null)
                {
                    imageUrl = await _imageService.UploadAsync(dto.Image);
                    _logger.LogInformation("Image uploaded successfully: {ImageUrl}", imageUrl);
                }

                var org = new Organization
                {
                    SSN = Guid.NewGuid(),
                    Name = dto.Name,
                    Address = dto.Address,
                    ContactInfo = dto.ContactInfo,
                    ImageUrl = imageUrl
                };

                _logger.LogInformation("Creating organization: {@Organization}", org);

                await _unitOfWork.Repository<Organization>().AddAsync(org);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Organization created successfully with SSN {SSN}", org.SSN);

                return await GetOrganizationByIdAsync(org.SSN)
                    ?? throw new Exception("Error mapping created organization");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding organization");
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogWarning("Transaction rolled back");
                throw;
            }
        }
        public async Task<GetOrganization?> GetOrganizationByIdAsync(Guid ssn)
        {
            _logger.LogInformation("Fetching organization with SSN {SSN}", ssn);

            var org = await _unitOfWork.Repository<Organization>()
                .FirstOrDefaultAsync(o => o.SSN == ssn);

            if (org == null)
            {
                _logger.LogWarning("Organization with SSN {SSN} not found", ssn);
                return null;
            }

            _logger.LogInformation("Organization found: {@Organization}", org);
            return MapToDto(org);
        }

        public async Task<IEnumerable<GetOrganization>> GetAllOrganizationsAsync()
        {
            _logger.LogInformation("Fetching all organizations");

            var list = await _unitOfWork.Repository<Organization>().GetAllAsync();

            _logger.LogInformation("Total organizations retrieved: {Count}", list.Count());

            return list.Select(o => MapToDto(o));
        }

        public async Task<(IEnumerable<GetOrganization> items, int totalCount)>
            GetPagedOrganizationsAsync(int pageNumber, int pageSize)
        {
            _logger.LogInformation("Paged request: PageNumber={Page} PageSize={Size}", pageNumber, pageSize);

            var (items, totalCount) = await _unitOfWork.Repository<Organization>()
                .GetPagedAsync(pageNumber, pageSize);

            _logger.LogInformation("Paged organizations retrieved: Count={Count} Total={Total}", items.Count(), totalCount);

            return (items.Select(o => MapToDto(o)), totalCount);
        }

        public async Task<GetOrganization> UpdateOrganizationAsync(Guid ssn, UpdateOrganization dto)
        {
            _logger.LogInformation("Updating organization {SSN}", ssn);

            var org = await _unitOfWork.Repository<Organization>()
                .FirstOrDefaultAsync(o => o.SSN == ssn);

            if (org == null)
            {
                _logger.LogWarning("Organization {SSN} not found for update", ssn);
                throw new Exception("Organization not found");
            }

            _logger.LogInformation("Original Organization Data: {@Organization}", org);

            if (!string.IsNullOrWhiteSpace(dto.Name))
                org.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Address))
                org.Address = dto.Address;
            if (!string.IsNullOrWhiteSpace(dto.ContactInfo))
                org.ContactInfo = dto.ContactInfo;

            string? imageUrl = null;

            if (dto.Image != null && dto.Image.Length > 0)
            {
               
                // Proceed with Delete and Upload...
                if (!string.IsNullOrEmpty(org.ImageUrl))
                    await _imageService.DeleteAsync(org.ImageUrl);

                org.ImageUrl = await _imageService.UploadAsync(dto.Image);
            }


            await _unitOfWork.Repository<Organization>().UpdateAsync(org);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Organization {SSN} updated successfully", ssn);

            return MapToDto(org);
        }

        public async Task<bool> DeleteOrganizationAsync(Guid ssn)
        {
            _logger.LogInformation("Deleting organization {SSN}", ssn);

            var repo = _unitOfWork.Repository<Organization>();
            var org = await repo.FirstOrDefaultAsync(o => o.SSN == ssn);

            if (org == null)
            {
                _logger.LogWarning("Delete failed: Organization {SSN} not found", ssn);
                return false;
            }
           

            if (org.ImageUrl != null)
            {
                await _imageService.DeleteAsync(org.ImageUrl);
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.OrganizationSSN == ssn);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            await repo.DeleteAsync(org);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Organization {SSN} deleted successfully", ssn);

            return true;
        }

        public async Task<GetOrganization?> GetOrganizationWithProgramsAsync(Guid ssn)
        {
            _logger.LogInformation("Fetching organization with programs: {SSN}", ssn);

            var list = await _unitOfWork.Repository<Organization>()
                .GetWithAdvancedIncludesAsync(
                    o => o.SSN == ssn,
                    q => q.Include(x => x.Programs)
                );

            var org = list.FirstOrDefault();

            if (org == null)
            {
                _logger.LogWarning("Organization {SSN} not found with programs", ssn);
                return null;
            }

            _logger.LogInformation("Organization {SSN} retrieved with {Count} programs", ssn, org.Programs.Count);

            return MapToDto(org, includeRelations: true);
        }

        public async Task<GetOrganization?> GetOrganizationWithAllRelationsAsync(Guid ssn)
        {
            _logger.LogInformation("Fetching organization with ALL relations: {SSN}", ssn);

            var list = await _unitOfWork.Repository<Organization>()
                .GetWithAdvancedIncludesAsync(
                    o => o.SSN == ssn,
                    q => q.Include(o => o.Programs),
                    q => q.Include(o => o.financialAids),
                    q => q.Include(o => o.caregivers),
                    q => q.Include(o => o.patientWorksAts)
                );

            var org = list.FirstOrDefault();

            if (org == null)
            {
                _logger.LogWarning("Organization {SSN} not found with all relations", ssn);
                return null;
            }

            _logger.LogInformation("Organization {SSN} retrieved with all relations", ssn);

            return MapToDto(org, includeRelations: true);
        }

        private GetOrganization MapToDto(Organization o, bool includeRelations = false)
        {
            var dto = new GetOrganization
            {
                SSN = o.SSN,
                Name = o.Name,
                Address = o.Address,
                ContactInfo = o.ContactInfo,
                ImageUrl  = o.ImageUrl
            };

            if (includeRelations)
            {
                dto.Programs = o.Programs.Select(p => new ProgramSummary
                {
                    ID = p.Id,
                    ProgramName = p.Name
                }).ToList();

                dto.FinancialAids = o.financialAids.Select(f => new FinancialAidSummary
                {
                    ID = f.Id,
                    percentage = f.percentage
                }).ToList();

                dto.Caregivers = o.caregivers.Select(c => new CaregiverSummary
                {
                    SSN = c.SSN,
                    Name = c.Name
                }).ToList();

                dto.PatientsWorking = o.patientWorksAts.Select(p => new PatientWorksSummary
                {
                    PatientSSN = p.PatientSSN,
                    PatientName = p.patient?.Name
                }).ToList();
            }

            return dto;
        }
    }
}
