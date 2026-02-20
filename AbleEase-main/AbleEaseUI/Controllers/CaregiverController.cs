using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.DTOs.CaregiverDTOs;
using AbleEaseCore.DTOs.PhysiotherapyCenterDTOs;
using AbleEaseCore.IServices;
using AbleEaseCore.Services;
using AbleEaseDomain.Enums;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AbleEaseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaregiverController : ControllerBase
    {
        private readonly ICaregiverService _caregiverService;
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CaregiverController(ICaregiverService caregiverService,IAccountService accountService , UserManager<ApplicationUser> userManager)
        {
            _caregiverService = caregiverService;
            _accountService = accountService;
            _userManager = userManager;
        }



        [HttpPost("register")]
        public async Task<IActionResult> RegisterPatient(
     [FromForm] RegisterCareGiver registerOrganization)
        {
            var addPatient = new AddCaregiver
            {
                Name = registerOrganization.Name,
                Address = registerOrganization.Address,
                ContactInfo = registerOrganization.ContactInfo,
                Image = registerOrganization.Image,
                BirthDate = registerOrganization.BirthDate,
                Gender = registerOrganization.Gender,
                OrganizationSSN = registerOrganization.OrganizationSSN,
                Experience = registerOrganization.Experience,
                PatientSSNs = registerOrganization.PatientSSNs

            };

            var contact = registerOrganization.ContactInfo;
            var last4 = contact.Length >= 4 ? contact.Substring(contact.Length - 4) : contact;

            var register = new RegisterDTO
            {
                Name = registerOrganization.Name,
                Email = registerOrganization.Email,
                PhoneNumber = registerOrganization.ContactInfo,
                Role = UserRole.Caregiver,
                Password = registerOrganization.Password,
                ConfirmPassword = registerOrganization.ConfirmPassword,
                Username = registerOrganization.Email.Split('@')[0] + last4,
            };

            var patient = await _caregiverService.AddCaregiverAsync(addPatient);

            var userId = await _accountService.Register(register);

            var user = await _userManager.FindByIdAsync(userId);
            user!.CaregiverSSN = patient.SSN; 

            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                Message = "User registered successfully",
                PatientSSN = patient.SSN
            });
        }


        [HttpPost("AddCaregiver")]
        public async Task<ActionResult<GetCaregiver>> AddCaregiver([FromForm] AddCaregiver dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _caregiverService.AddCaregiverAsync(dto);
                return CreatedAtAction(nameof(GetCaregiver), new { ssn = result.SSN }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the caregiver" });
            }
        }

        [HttpGet("GetCaregiver/{ssn:guid}")]
        public async Task<ActionResult<GetCaregiver>> GetCaregiver(
            Guid ssn,
            [FromQuery] bool includeDetails = false)
        {
            var caregiver = await _caregiverService.GetCaregiverBySSNAsync(ssn, includeDetails);

            if (caregiver == null)
                return NotFound(new { message = $"Caregiver with SSN {ssn} not found" });

            return Ok(caregiver);
        }

        [HttpGet("GetAllCaregivers")]
        public async Task<ActionResult<IEnumerable<GetCaregiver>>> GetAllCaregivers()
        {
            try
            {
                var caregivers = await _caregiverService.GetAllCaregiversAsync();
                return Ok(caregivers);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving caregivers" });
            }
        }

        [HttpGet("GetPagedCaregivers")]
        public async Task<ActionResult> GetPagedCaregivers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be greater than 0" });

            if (pageSize > 100)
                return BadRequest(new { message = "Page size cannot exceed 100" });

            try
            {
                var (caregivers, totalCount) = await _caregiverService
                    .GetPagedCaregiversAsync(pageNumber, pageSize);

                return Ok(new
                {
                    data = caregivers,
                    pagination = new
                    {
                        totalCount,
                        pageNumber,
                        pageSize,
                        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                        hasNextPage = pageNumber * pageSize < totalCount,
                        hasPreviousPage = pageNumber > 1
                    }
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving caregivers" });
            }
        }

        [HttpGet("GetCaregiversByOrganization/{organizationSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetCaregiver>>> GetCaregiversByOrganization(
            Guid organizationSSN)
        {
            try
            {
                var caregivers = await _caregiverService.GetCaregiversByOrganizationAsync(organizationSSN);
                return Ok(caregivers);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving caregivers" });
            }
        }

        [HttpGet("GetCaregiversByOrganizationWithoutPatientsAndReports/{organizationSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetCaregiver>>> GetCaregiversByOrganizationSP(
            Guid organizationSSN)
        {
            try
            {
                var caregivers = await _caregiverService.GetCaregiversByOrganizationSpAsync(organizationSSN);
                return Ok(caregivers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving caregivers", details = ex.Message });
            }
        }

        [HttpPut("UpdateCaregiver/{ssn:guid}")]
        public async Task<ActionResult<GetCaregiver>> UpdateCaregiver(
            Guid ssn,
            [FromForm] UpdateCaregiver dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _caregiverService.UpdateCaregiverAsync(ssn, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the caregiver" });
            }
        }

        [HttpPatch("{caregiverSSN:guid}/assign-organization/{organizationSSN:guid}")]
        public async Task<ActionResult> AssignToOrganization(Guid caregiverSSN, Guid organizationSSN)
        {
            try
            {
                var result = await _caregiverService.AssignCaregiverToOrganizationAsync(
                    caregiverSSN,
                    organizationSSN);

                return Ok(new
                {
                    message = "Caregiver assigned to organization successfully"
                });
            }
            catch (CaregiverAlreadyAssignedException ex)
            {
                return Conflict(new
                {
                    message = ex.Message,
                    caregiverSSN = ex.CaregiverSSN,
                    caregiverName = ex.CaregiverName,
                    currentOrganizationSSN = ex.CurrentOrganizationSSN,
                    currentOrganizationName = ex.CurrentOrganizationName
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while assigning caregiver to organization" });
            }
        }

        [HttpPatch("{caregiverSSN:guid}/remove-organization")]
        public async Task<ActionResult> RemoveFromOrganization(Guid caregiverSSN)
        {
            try
            {
                var result = await _caregiverService.RemoveCaregiverFromOrganizationAsync(caregiverSSN);
                return Ok(new { message = "Caregiver removed from organization successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while removing caregiver" });
            }
        }

        [HttpDelete("DeleteCaregiver/{ssn:guid}")]
        public async Task<ActionResult> DeleteCaregiver(Guid ssn)
        {
            try
            {
                var result = await _caregiverService.DeleteCaregiverAsync(ssn);

                if (!result)
                    return NotFound(new { message = $"Caregiver with SSN {ssn} not found" });

                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the caregiver" });
            }
        }

        [HttpPost("AssignPatients/{caregiverSSN:guid}/assign-patients")]
        public async Task<ActionResult> AssignPatients(
            Guid caregiverSSN,
            [FromForm] AssignPatientsRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.PatientSSNs == null || !request.PatientSSNs.Any())
                return BadRequest(new { message = "At least one patient SSN is required" });

            try
            {
                var result = await _caregiverService.AssignPatientsAsync(caregiverSSN, request.PatientSSNs);
                return Ok(new { message = $"{request.PatientSSNs.Count} patient(s) assigned successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while assigning patients" });
            }
        }

        [HttpDelete("{caregiverSSN:guid}/UnassignPatient/{patientSSN:guid}")]
        public async Task<ActionResult> UnassignPatient(Guid caregiverSSN, Guid patientSSN)
        {
            try
            {
                var result = await _caregiverService.UnassignPatientAsync(caregiverSSN, patientSSN);
                return Ok(new { message = "Patient unassigned successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while unassigning patient" });
            }
        }

        [HttpDelete("{caregiverSSN:guid}/UnassignAllPatients")]
        public async Task<ActionResult> UnassignAllPatients(Guid caregiverSSN)
        {
            try
            {
                var result = await _caregiverService.UnassignAllPatientsAsync(caregiverSSN);
                return Ok(new { message = "All patients unassigned successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while unassigning patients" });
            }
        }

        [HttpGet("GetCaregiversWithPatients")]
        public async Task<ActionResult<IEnumerable<GetCaregiver>>> GetCaregiversWithPatients()
        {
            try
            {
                var caregivers = await _caregiverService.GetCaregiversWithPatientsAsync();
                return Ok(caregivers);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving caregivers" });
            }
        }
    }     
}