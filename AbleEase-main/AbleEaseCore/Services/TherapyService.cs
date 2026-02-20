using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.PhysicalTherapyDTOs;
using AbleEaseCore.DTOs.ProgramDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.IRepositeries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AbleEaseCore.Services
{
    public class TherapyService : ITherapyService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProgramService> _logger;
        private readonly IImageService _imageService;

        public TherapyService(IUnitOfWork unitOfWork, ILogger<ProgramService> logger, IImageService imageService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _imageService = imageService;
        }
        public async Task<GetTherapy> CreateTherapyAsync(AddTherapy therapyDto)
        {








            _logger.LogInformation("AddTherapyAsync started");

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                _logger.LogInformation("Transaction started");

                if (await _unitOfWork.Repository<PhysiotherapyCenter>().FirstOrDefaultAsync(o => o.SSN == therapyDto.CenterID) == null)
                    throw new Exception("Center not found");
                string? imageUrl = null;

                if (therapyDto.Image != null)
                {
                    imageUrl = await _imageService.UploadAsync(therapyDto.Image);
                }

                var newProgram = new PhysicalTherapy
                {
                    Id = Guid.NewGuid(),

                    Name = therapyDto.Name,
                    PricePerHour = therapyDto.PricePerHour,
                    duration = therapyDto.duration,
                    Doctorname = therapyDto.Doctorname,
                    therapyDetails = therapyDto.therapyDetails,
                    
                    Date = therapyDto.Date,
                    CenterID = therapyDto.CenterID,
                    PatientSSN = therapyDto.PatientSSN,
                    ImageUrl = imageUrl

                };
                _logger.LogInformation("Creating Therapy: {@PhysicalTherapy}", newProgram);

                await _unitOfWork.Repository<PhysicalTherapy>().AddAsync(newProgram);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation($"Therapy created successfully with Center SSN {newProgram.CenterID} and Id {newProgram.Id}");

                return await GetByIdAsync(newProgram.Id)
                    ?? throw new Exception("Error mapping created therapy");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding therapy");
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogWarning("Transaction rolled back");
                throw;
            }

        }

       

        public async Task<bool> DeleteTherapyAsync(Guid therapySsn)
        {
            _logger.LogInformation($"Deleting therapy OSSN ID {therapySsn}");

            var repo = _unitOfWork.Repository<PhysicalTherapy>();
            var program = await repo.FirstOrDefaultAsync(p => (p.Id == therapySsn ));


            if (program == null)
            {
                _logger.LogWarning($"Delete failed: therapy {therapySsn} not found");
                return false;
            }

            

            if (program.ImageUrl != null)
            {
                await _imageService.DeleteAsync(program.ImageUrl);
            }

            await repo.DeleteAsync(program);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"therapy deleted successfully  ID {therapySsn}");


            return true;
        }

        public async Task<IEnumerable<GetTherapy>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all therapies");

            var list = await _unitOfWork.Repository<PhysicalTherapy>().GetWithAdvancedIncludesAsync(t => t.PatientSSN == null, q => q.Include(t => t.center) );

            _logger.LogInformation("Total therapies retrieved: {Count}", list.Count());

            var getTherapies = new List<GetTherapy>();

           
            return list.Select(o => MapToDto(o, true));
           
        }

        public async Task<GetTherapy?> GetByIdAsync(Guid therapySsn)
        {
            _logger.LogInformation($"Fetching therapy with id {therapySsn}");

            var therapy1 = await _unitOfWork.Repository<PhysicalTherapy>()
                .FindIncludingAsync(t => t.Id == therapySsn , t => t.patient!, t => t.center!);

            if (therapy1.First() == null)
            {
                _logger.LogWarning($"Therapy with Id {therapySsn} not found");
                return null;
            }
          var  therapy = therapy1.First();

            _logger.LogInformation($"Therapy found: {therapy}");
          return MapToDto(therapy,true);
        }

        public async Task<IEnumerable<GetTherapy>> GetCenterJoinedTherapies(Guid centerSsn)
        {
            _logger.LogInformation($"Fetching joined therapies of center with id {centerSsn}");

            var joinedTherapies = await _unitOfWork.Repository<PhysicalTherapy>()
                .FindIncludingAsync(t => t.CenterID == centerSsn && t.PatientSSN != null, t => t.center!, t => t.patient!);

            _logger.LogInformation("Total therapies retrieved: {Count}", joinedTherapies.Count());

            var getTherapies = new List<GetTherapy>();

        

            return joinedTherapies.Select(o => MapToDto(o, true));





        }

        public async Task<IEnumerable<GetTherapy>> GetCenterUnJoinedTherapies(Guid centerSsn)
        {
            _logger.LogInformation($"Fetching  unjoined therapies of center with id {centerSsn}");

            var joinedTherapies = await _unitOfWork.Repository<PhysicalTherapy>()
                .FindIncludingAsync(t => t.CenterID == centerSsn && t.PatientSSN == null, t => t.center!, t => t.patient!);

            _logger.LogInformation("Total therapies retrieved: {Count}", joinedTherapies.Count());

            var getTherapies = new List<GetTherapy>();

         

            return joinedTherapies.Select(o => MapToDto(o, true));


        }

        public async Task<IEnumerable<GetTherapy>> GetPatientTherapies(Guid patientSSN)
        {
            _logger.LogInformation($"Fetching  therapies of cpatient with id {patientSSN}");

            var joinedTherapies = await _unitOfWork.Repository<PhysicalTherapy>()
                .FindIncludingAsync( t => t.PatientSSN == patientSSN, t => t.center!, t => t.patient!);

            _logger.LogInformation("Total therapies retrieved: {Count}", joinedTherapies.Count());

            var getTherapies = new List<GetTherapy>();

           

            return joinedTherapies.Select(o => MapToDto(o,true));

        }

        public async Task<GetTherapy> UpdateTherapyAsync( UpdateTherapy therapyDto)
        {
            _logger.LogInformation($"Updating therapy {therapyDto.Id}");

            var org = await _unitOfWork.Repository<PhysicalTherapy>()
                .FirstOrDefaultAsync(t => t.Id == therapyDto.Id);

            if (org == null)
            {
                _logger.LogWarning($"therapy {therapyDto.Id} not found for update");
                throw new Exception("therapy not found");
            }

            _logger.LogInformation($"Original Therapy Data: {org}");


            string? imageUrl = null;

            if (therapyDto.Image != null)
            {
                if (org.ImageUrl != null)
                    await _imageService.DeleteAsync(org.ImageUrl);
                
                imageUrl = await _imageService.UploadAsync(therapyDto.Image);
            }


            org.Id = therapyDto.Id;
             org.Name    = therapyDto.Name;
            org.duration = therapyDto.duration;
           org. Doctorname = therapyDto.Doctorname;
            org.Date = therapyDto.Date;
            org.PricePerHour = therapyDto.PricePerHour;
            org.PatientSSN = therapyDto.PatientSSN;
            org.CenterID = therapyDto.CenterID;
            org.ImageUrl = imageUrl;




            await _unitOfWork.Repository<PhysicalTherapy>().UpdateAsync(org);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($" {therapyDto.Id} updated successfully");

            return MapToDto(org);
        }

       

        private GetTherapy MapToDto(PhysicalTherapy p, bool includeRelations = false)
        {
            var dto = new GetTherapy
            {

                Id = p.Id,
                Name = p.Name,
                Date = p.Date,
                therapyDetails = p.therapyDetails,
                duration = p.duration,
                Doctorname = p.Doctorname,
                PatientSSN = p.PatientSSN,
                CenterID = p.CenterID,
                ImageUrl = p.ImageUrl,
                PricePerHour = p.PricePerHour
              





            };

            if (includeRelations)
            {

                if (p.patient != null)
                {

                    var patientsum = new PatientSummaryTherapy
                    {
                        PatientName = p.patient!.Name,
                        gender = p.patient.Gender,
                        SSN = p.patient.SSN,
                        ContactInfo = p.patient.ContactInfo



                    };
                    dto.patient = patientsum;
                }

                if (p.center != null)
                {

                    var centersum = new CenterSummary()
                    {
                        Name = p.center!.Name,
                        ContactInfo = p.center!.ContactInfo,
                        Location = p.center!.Location,
                        SSN = p.center!.SSN,
                        imgaeUrl = p.center!.ImageUrl
                        


                    };
                    dto.center = centersum;
                }


            }

            return dto;
        }

       
    }
}
