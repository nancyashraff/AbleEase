using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PhysiotherapyCenterDTOs;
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
    public class CenterService : ICenterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CenterService> _logger;
        private readonly IImageService _imageService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CenterService(IUnitOfWork unitOfWork, ILogger<CenterService> logger, IImageService imageService, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _imageService = imageService;
            _userManager = userManager;
        }

        // ======================================================
        // ADD
        // ======================================================
        public async Task<GetCenter> AddCenterAsync(AddCenter dto)
        {
            _logger.LogInformation("AddOrganizationAsync started");

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                _logger.LogInformation("Transaction started");


                string? imageUrl = null;

                if (dto.Image != null)
                {
                    imageUrl = await _imageService.UploadAsync(dto.Image);
                }


                var org = new PhysiotherapyCenter
                {
                    SSN = Guid.NewGuid(),
                    Name = dto.Name,
                    Location = dto.Location,
                    ContactInfo = dto.ContactInfo,
                    ImageUrl = imageUrl
                };

                _logger.LogInformation("Creating Center: {@PhysiotherapyCenter}", org);

                await _unitOfWork.Repository<PhysiotherapyCenter>().AddAsync(org);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Center created successfully with SSN {SSN}", org.SSN);

                return await GetCenterByIdAsync(org.SSN)
                    ?? throw new Exception("Error mapping created Center");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding organization");
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogWarning("Transaction rolled back");
                throw;
            }
        }

        // ======================================================
        // GET BY ID
        // ======================================================
        public async Task<GetCenter?> GetCenterByIdAsync(Guid ssn)
        {
            _logger.LogInformation("Fetching center with SSN {SSN}", ssn);

            var org = await _unitOfWork.Repository<PhysiotherapyCenter>()
                .FirstOrDefaultAsync(o => o.SSN == ssn);

            if (org == null)
            {
                _logger.LogWarning("Center with SSN {SSN} not found", ssn);
                return null;
            }

            _logger.LogInformation("Center found: {@PhysiotherapyCenter}", org);
            return MapToDto(org);
        }

        // ======================================================
        // GET ALL
        // ======================================================
        public async Task<IEnumerable<GetCenter>> GetAllCentersAsync()
        {
            _logger.LogInformation("Fetching all centers");

            var list = await _unitOfWork.Repository<PhysiotherapyCenter>().GetAllAsync();

            _logger.LogInformation("Total centers retrieved: {Count}", list.Count());

            return list.Select(o => MapToDto(o));
        }

        // ======================================================
        // PAGED
        // ======================================================
        public async Task<(IEnumerable<GetCenter> items, int totalCount)>
            GetPagedCentersAsync(int pageNumber, int pageSize)
        {
            _logger.LogInformation("Paged request: PageNumber={Page} PageSize={Size}", pageNumber, pageSize);

            var (items, totalCount) = await _unitOfWork.Repository<PhysiotherapyCenter>()
                .GetPagedAsync(pageNumber, pageSize);

            _logger.LogInformation("Paged centers retrieved: Count={Count} Total={Total}", items.Count(), totalCount);

            return (items.Select(o => MapToDto(o)), totalCount);
        }

        // ======================================================
        // UPDATE
        // ======================================================
        public async Task<GetCenter> UpdateCenterAsync(Guid ssn, UpdateCenter dto)
        {
            _logger.LogInformation("Updating center {SSN}", ssn);

            var org = await _unitOfWork.Repository<PhysiotherapyCenter>()
                .FirstOrDefaultAsync(o => o.SSN == ssn);

            if (org == null)
            {
                _logger.LogWarning("Center {SSN} not found for update", ssn);
                throw new Exception("Center not found");
            }

            _logger.LogInformation("Original Center Data: {@Center}", org);

            if (!string.IsNullOrWhiteSpace(dto.Name))
                org.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Location))
                org.Location = dto.Location;
            if (!string.IsNullOrWhiteSpace(dto.ContactInfo))
                org.ContactInfo = dto.ContactInfo;

            string? imageUrl = null;

            if (dto.Image != null)
            {
                await _imageService.DeleteAsync(org.ImageUrl);
                imageUrl = await _imageService.UploadAsync(dto.Image);
            }
            org.ImageUrl = imageUrl;


            await _unitOfWork.Repository<PhysiotherapyCenter>().UpdateAsync(org);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Center {SSN} updated successfully", ssn);

            return MapToDto(org);
        }

        // ======================================================
        // DELETE
        // ======================================================
        public async Task<bool> DeleteCenterAsync(Guid ssn)
        {
            _logger.LogInformation("Deleting center {SSN}", ssn);

            var repo = _unitOfWork.Repository<PhysiotherapyCenter>();
            var org = await repo.FirstOrDefaultAsync(o => o.SSN == ssn);

            if (org == null)
            {
                _logger.LogWarning("Delete failed: Center {SSN} not found", ssn);
                return false;
            }


            if (org.ImageUrl != null)
            {
                await _imageService.DeleteAsync(org.ImageUrl);
            }


            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CenterSSN == ssn);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            await repo.DeleteAsync(org);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Center {SSN} deleted successfully", ssn);

            return true;
        }

        // ======================================================
        // SPECIAL 1 — Organization + Programs
        // ======================================================
        public async Task<GetCenter?> GetOrganizationWithUNJoinedTherapiesAsync(Guid ssn)
        {
            _logger.LogInformation("Fetching center with unjoined therapies: {SSN}", ssn);

            var list = await _unitOfWork.Repository<PhysiotherapyCenter>()
        .FindIncludingAsync(
            o => o.SSN == ssn,
            x => x.physicalTherapies
        );

            var org = list.FirstOrDefault();

            if (org == null)
            {
                _logger.LogWarning("Center {SSN} not found with Therapies", ssn);
                return null;
            }

            
            org.physicalTherapies = org.physicalTherapies
                .Where(t => t.PatientSSN == null)
                .ToList();

            _logger.LogInformation(
                "Center {SSN} retrieved with {Count} unjoined therapies",
                ssn,
                org.physicalTherapies.Count
            );

            return MapToDto(org, includeRelations: true);
        }


        public async Task<GetCenter?> GetOrganizationWithJoinedTherapiesAsync(Guid ssn)
        {
            _logger.LogInformation("Fetching center with unjoined therapies: {SSN}", ssn);

            var list = await _unitOfWork.Repository<PhysiotherapyCenter>()
        .FindIncludingAsync(
            o => o.SSN == ssn,
            x => x.physicalTherapies
        );

            var org = list.FirstOrDefault();

            if (org == null)
            {
                _logger.LogWarning("Center {SSN} not found with Therapies", ssn);
                return null;
            }

            // ⬅️ فلترة الـ unjoined هنا بعد الـ include
            org.physicalTherapies = org.physicalTherapies
                .Where(t => t.PatientSSN != null)
                .ToList();

            _logger.LogInformation(
                "Center {SSN} retrieved with {Count} unjoined therapies",
                ssn,
                org.physicalTherapies.Count
            );

            return MapToDto(org, includeRelations: true);
        }

        
     

        // ======================================================
        // MAPPING
        // ======================================================
        private GetCenter MapToDto(PhysiotherapyCenter o, bool includeRelations = false)
        {
            GetCenter dto = new GetCenter
            {
                SSN = o.SSN,
                Name = o.Name,
                Location = o.Location,
                ContactInfo = o.ContactInfo,
                ImageUrl = o.ImageUrl
               
                
                
              
            };

            if (includeRelations)
            {
                var therapies = o.physicalTherapies;

                List<TherapySummary> therapiesSum = new List<TherapySummary>(); 

                foreach( var therapy in therapies)
                {
                    therapiesSum.Add(new TherapySummary
                    {
                        Id = therapy.Id,
                        Name =therapy.Name,
                        duration = therapy.duration,
                        Doctorname = therapy.Doctorname,
                        Date = therapy.Date,
                        PatientSSN = therapy.PatientSSN,
                        PricePerHour = therapy.PricePerHour,
                        therapyDetails = therapy.therapyDetails,
                        ImageUrl = therapy.ImageUrl
                        

                    });

                    dto.physicalTherapies = therapiesSum;


                }
                

               
            }

            return dto;
        }

        
    }
}
