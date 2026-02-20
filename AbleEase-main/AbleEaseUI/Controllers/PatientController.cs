using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.ProgramDTOs;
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
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PatientsController(IPatientService patientService, IAccountService accountService, UserManager<ApplicationUser> userManager)
        {
            _patientService = patientService;
            _accountService = accountService;
            _userManager = userManager;
        }


        [HttpPost("register")]
        public async Task<IActionResult> RegisterPatient(
           RegisterPatientDto registerPatientDto)
        {
            // 1️⃣ اعمل Patient (كودك زي ما هو)
            var addPatient = new AddPatient
            {
                Name = registerPatientDto.Name,
                Address = registerPatientDto.Address,
                ContactInfo = registerPatientDto.ContactInfo,
                BirthDate = registerPatientDto.BirthDate,
                RelativeSSN = registerPatientDto.RelativeSSN,
                Gender = registerPatientDto.Gender
            };

            // تأكد إن الرقم فيه على الأقل 4 أحرف
            var contact = registerPatientDto.ContactInfo;
            var last4 = contact.Length >= 4 ? contact.Substring(contact.Length - 4) : contact;



            var register = new RegisterDTO
            {
                Name = registerPatientDto.Name,
                Email = registerPatientDto.Email,
                PhoneNumber = registerPatientDto.ContactInfo,
                Role = UserRole.Patient,
                Password = registerPatientDto.Password,
                ConfirmPassword = registerPatientDto.ConfirmPassword,
                Username = registerPatientDto.Email.Split('@')[0] + last4,
            };
            var patient = await _patientService.AddPatientAsync( addPatient);

            // 2️⃣ اعمل User
            var userId = await _accountService.Register(register);

            // 3️⃣ اربطهم
            var user = await _userManager.FindByIdAsync(userId);
            user!.PatientSSN= patient.SSN; // أو Id حسب عندك

            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                Message = "Patient registered successfully",
                PatientSSN = patient.SSN
            });
        }
    

    [HttpPost("AddPatient")]
        public async Task<ActionResult<GetPatient>> AddPatient([FromBody] AddPatient dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _patientService.AddPatientAsync(dto);
                return CreatedAtAction(nameof(GetPatient), new { ssn = result.SSN }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the patient" });
            }
        }

        [HttpGet("GetPatientBySSN/{ssn:guid}")]
        public async Task<ActionResult<GetPatient>> GetPatient(Guid ssn)
        {
            var patient = await _patientService.GetPatientBySSNAsync(ssn);
            if (patient == null)
                return NotFound(new { message = $"Patient with SSN {ssn} not found" });

            return Ok(patient);
        }

        [HttpGet("GetAllPatients")]
        public async Task<ActionResult<IEnumerable<GetPatient>>> GetAllPatients()
        {
            var patients = await _patientService.GetAllPatientsAsync();
            return Ok(patients);
        }

        [HttpGet("GetAllPatientsUsernames")]
        public async Task<ActionResult<IEnumerable<PatientUsername>>> GetAllPatientsUsernames()
        {
            var patients = await _patientService.GetPatientsWithUsernames();
            return Ok(patients);
        }


        [HttpGet("GetAllPatientsUsernamesRealtive")]
        public async Task<ActionResult<IEnumerable<PatientUsername>>> GetAllPatientsUsernamesRelative()
        {
            var patients = await _patientService.GetPatientsWithUsernamesToSignRelative();
            return Ok(patients);
        }

        [HttpPut("UpdatePatient/{ssn:guid}")]
        public async Task<ActionResult<GetPatient>> UpdatePatient(
            Guid ssn, [FromBody] UpdatePatient dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _patientService.UpdatePatientAsync(ssn, dto);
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
                return StatusCode(500, new { message = "An error occurred while updating the patient" });
            }
        }

        [HttpDelete("DeletePatient/{ssn:guid}")]
        public async Task<ActionResult> DeletePatient(Guid ssn)
        {
            var result = await _patientService.DeletePatientAsync(ssn);
            if (!result)
                return NotFound(new { message = $"Patient with SSN {ssn} not found" });

            return NoContent();
        }

        [HttpGet("GetPagedPatients")]
        public async Task<ActionResult> GetPagedPatients(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be greater than 0" });

            var (patients, totalCount) = await _patientService.GetPagedPatientsAsync(
                pageNumber, pageSize);

            return Ok(new
            {
                data = patients,
                pagination = new
                {
                    totalCount,
                    pageNumber,
                    pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            });
        }

        [HttpGet("comprehensive-summary")]
        public async Task<ActionResult<IEnumerable<ComprehensivePatientSummary>>> GetComprehensiveSummary()
        {
            try
            {
                var summary = await _patientService.GetComprehensivePatientSummaryAsync();
                return Ok(summary);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving the comprehensive patient summary"
                });
            }
        }

        [HttpGet("GetProgramByPatientSSN/{ssn:guid}")]
        [ProducesResponseType(typeof(GetProgram), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GetProgram>> GetProgramByPatientSSN(Guid ssn)
        {
            try
            {
                var program = await _patientService.GetProgramByPatientSSNAsync(ssn);

                if (program == null)
                {
                    return NotFound(new { message = $"No program found for patient with SSN {ssn}" });
                }

                return Ok(program);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving the program" });
            }
        }

        [HttpGet("organization/{organizationSsn:guid}/with-usernames")]
        [ProducesResponseType(typeof(IEnumerable<PatientUsername>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<PatientUsername>>> GetPatientsWithUsernamesForOrganizations(
            Guid organizationSsn
            )
        {
            try
            {
                var patients = await _patientService.GetPatientsWithUsernamesForOrganizations(
                    organizationSsn                    );

                return Ok(patients);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving patients" });
            }
        }
    }
}