using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Enums;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
 
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationService _orgService;
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrganizationsController(IOrganizationService orgService, IAccountService accountService, UserManager<ApplicationUser> userManager)
        {
            _orgService = orgService;
            _accountService = accountService;
            _userManager = userManager;
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> RegisterPatient(
         [FromForm] RegisterOrganization registerOrganization)
        {
            var addPatient = new AddOrganization
            {
                Name = registerOrganization.Name,
                Address = registerOrganization.Address,
                ContactInfo = registerOrganization.ContactInfo,
                Image = registerOrganization.Image,

                
            };

            var contact = registerOrganization.ContactInfo;
            var last4 = contact.Length >= 4 ? contact.Substring(contact.Length - 4) : contact;

            var register = new RegisterDTO
            {
                Name = registerOrganization.Name,
                Email = registerOrganization.Email,
                PhoneNumber = registerOrganization.ContactInfo,
                Role = UserRole.Organization,
                Password = registerOrganization.Password,
                ConfirmPassword = registerOrganization.ConfirmPassword,
                Username = registerOrganization.Email!.Split('@')[0] + last4,

            };

            var patient = await _orgService.AddOrganizationAsync(addPatient);

            var userId = await _accountService.Register(register);

            var user = await _userManager.FindByIdAsync(userId);
            user!.OrganizationSSN = patient.SSN;

            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                Message = "Patient registered successfully",
                PatientSSN = patient.SSN
            });
        }

        [HttpPost("AddOrganization")]
        [Consumes("multipart/form-data")]

        public async Task<ActionResult<GetOrganization>> AddOrganization([FromForm] AddOrganization dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _orgService.AddOrganizationAsync(dto);
                return CreatedAtAction(nameof(GetOrganizationById), new { ssn = result.SSN }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch
            {
                return StatusCode(500, new { message = "Error occurred while creating organization" });
            }
        }

        [HttpGet("GetOrganization/{ssn:guid}")]
        public async Task<ActionResult<GetOrganization>> GetOrganizationById(Guid ssn)
        {
            var org = await _orgService.GetOrganizationByIdAsync(ssn);
            if (org == null)
                return NotFound(new { message = $"Organization with SSN {ssn} not found" });

            return Ok(org);
        }

        [HttpGet("GetAllOrganizations")]
        public async Task<ActionResult<IEnumerable<GetOrganization>>> GetAllOrganizations()
        {
            var list = await _orgService.GetAllOrganizationsAsync();
            
            return Ok(list);
        }


        [HttpGet("GetAllOrganizationsUsernames")]
        public async Task<ActionResult<IEnumerable<PatientUsername>>> GetAllPatientsUsernames()
        {
            var patients = await _orgService.GetOrganizationsWithUsernames();
            return Ok(patients);
        }

        // ======================================================
        // UPDATE
        // ======================================================
        [HttpPut("UpdateOrganization/{ssn:guid}")]
        [Consumes("multipart/form-data")]

        public async Task<ActionResult<GetOrganization>> UpdateOrganization(
            Guid ssn, [FromForm] UpdateOrganization dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _orgService.UpdateOrganizationAsync(ssn, dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("DeleteOrganization/{ssn:guid}")]
        public async Task<ActionResult> DeleteOrganization(Guid ssn)
        {
            var deleted = await _orgService.DeleteOrganizationAsync(ssn);

            if (!deleted)
                return NotFound(new { message = $"Organization with SSN {ssn} not found" });

            return NoContent();
        }

        [HttpGet("GetPagedOrganizations")]
        public async Task<ActionResult> GetPagedOrganizations(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be > 0" });

            var (items, totalCount) =
                await _orgService.GetPagedOrganizationsAsync(pageNumber, pageSize);

            return Ok(new
            {
                data = items,
                pagination = new
                {
                    totalCount,
                    pageNumber,
                    pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            });
        }

        [HttpGet("GetOrganizationWithPrograms/{ssn:guid}")]
        public async Task<ActionResult<GetOrganization>> GetOrganizationWithPrograms(Guid ssn)
        {
            var org = await _orgService.GetOrganizationWithProgramsAsync(ssn);

            if (org == null)
                return NotFound(new { message = $"Organization with SSN {ssn} not found" });

            return Ok(org);
        }

        [HttpGet("GetOrganizationWithAllRelations/{ssn:guid}")]
        public async Task<ActionResult<GetOrganization>> GetOrganizationWithAllRelations(Guid ssn)
        {
            var org = await _orgService.GetOrganizationWithAllRelationsAsync(ssn);

            if (org == null)
                return NotFound(new { message = $"Organization with SSN {ssn} not found" });

            return Ok(org);
        }
    }
}
