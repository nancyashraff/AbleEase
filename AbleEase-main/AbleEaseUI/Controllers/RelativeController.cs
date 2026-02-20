using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.DTOs.CaregiverDTOs;
using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.DTOs.RelativesDTOs;
using AbleEaseCore.IServices;
using AbleEaseCore.Services;
using AbleEaseDomain.Enums;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RelativeController : ControllerBase
    {

        private readonly IRelativeService _relativeService;
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterRelative> _logger;

        public RelativeController(IRelativeService relativeService, IAccountService accountService , UserManager<ApplicationUser> userManager,ILogger<RegisterRelative> logger)
        {
            _relativeService = relativeService;
            _accountService = accountService;
            _userManager = userManager;
            _logger = logger;
        }





        [HttpPost("register")]
        public async Task<IActionResult> RegisterPatient(
           [FromBody] RegisterRelative registerOrganization)
        {
            if (!ModelState.IsValid)
            {
                // هيرجع كل الأخطاء في شكل JSON
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                );


           


                _logger.LogInformation("ModelState errors: {@Errors}", errors);



                return BadRequest(new { Errors = errors });
            }

            try
            {
                // 1️⃣ Create Relative
                var addRelative = new AddRelative
                {
                    Name = registerOrganization.Name,
                    Address = registerOrganization.Address,
                    ContactInfo = registerOrganization.ContactInfo,
                    BirthDate = registerOrganization.BirthDate,
                    Gender = registerOrganization.Gender,
                    PatientSSN = registerOrganization.PatientSSN
                };

                var relative = await _relativeService.AddRelativeAsync(addRelative);

                var contact = registerOrganization.ContactInfo;
                var last4 = contact.Length >= 4 ? contact.Substring(contact.Length - 4) : contact;

                // 2️⃣ Create User
                var register = new RegisterDTO
                {
                    Name = registerOrganization.Name,
                    Email = registerOrganization.Email,
                    PhoneNumber = registerOrganization.ContactInfo,
                    Role = UserRole.Relative,
                    Password = registerOrganization.Password,
                    ConfirmPassword = registerOrganization.ConfirmPassword,
                    Username = registerOrganization.Email.Split('@')[0] + last4
                               
                };

                var userId = await _accountService.Register(register);

                // 3️⃣ Link User ↔ Relative
                var user = await _userManager.FindByIdAsync(userId);
                user!.RelativeSSN = relative.SSN;

                await _userManager.UpdateAsync(user);

                // ✅ Response
                return Ok( new
                {

                message =     "Relative registered successfully"

                }
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while registering relative",
                    Error = ex.Message
                });
            }
        }

        [HttpPost("AddRelative")]
        public async Task<ActionResult<GetRelative>> AddRelative([FromBody] AddRelative dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _relativeService.AddRelativeAsync(dto);
                return CreatedAtAction(nameof(GetRelative), new { ssn = result.SSN }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the relative" });
            }
        }

        [HttpGet("GetRelative/{ssn:guid}")]
        public async Task<ActionResult<GetRelative>> GetRelative(Guid ssn)
        {
            var relative = await _relativeService.GetRelativeBySSNAsync(ssn);

            if (relative == null)
                return NotFound(new { message = $"Relative with SSN {ssn} not found" });

            return Ok(relative);
        }

        [HttpGet("GetAllRelatives")]
        public async Task<ActionResult<IEnumerable<GetRelative>>> GetAllRelatives()
        {
            try
            {
                var relatives = await _relativeService.GetAllRelativesAsync();
                return Ok(relatives);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving relatives" });
            }
        }

        [HttpGet("GetPagedRelatives")]
        public async Task<ActionResult> GetPagedRelatives(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be greater than 0" });

            if (pageSize > 100)
                return BadRequest(new { message = "Page size cannot exceed 100" });

            try
            {
                var (relatives, totalCount) = await _relativeService.GetPagedRelativesAsync(pageNumber, pageSize);

                return Ok(new
                {
                    data = relatives,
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
                return StatusCode(500, new { message = "An error occurred while retrieving relatives" });
            }
        }

        [HttpPut("UpdateRelative/{ssn:guid}")]
        public async Task<ActionResult<GetRelative>> UpdateRelative(
            Guid ssn,
            [FromBody] UpdateRelative dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _relativeService.UpdateRelativeAsync(ssn, dto);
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
                return StatusCode(500, new { message = "An error occurred while updating the relative" });
            }
        }

        [HttpDelete("DeleteRelative/{ssn:guid}")]
        public async Task<ActionResult> DeleteRelative(Guid ssn)
        {
            try
            {
                var result = await _relativeService.DeleteRelativeAsync(ssn);

                if (!result)
                    return NotFound(new { message = $"Relative with SSN {ssn} not found" });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the relative" });
            }
        }
    }
}
