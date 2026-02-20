using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.DTOs.OrganiztaionDTOs;
using AbleEaseCore.DTOs.PhysiotherapyCenterDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Enums;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CenterController : ControllerBase
    {
        private readonly ICenterService _service;
        private readonly ILogger<CenterController> _logger;
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CenterController(ICenterService service, ILogger<CenterController> logger, IAccountService accountService, UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _logger = logger;
            _accountService = accountService;
            _userManager = userManager;
        }



        [HttpPost("register")]
        public async Task<IActionResult> RegisterPatient(
       [FromForm] RegisterCenter registerOrganization)
        {
            // 1️⃣ اعمل Patient (كودك زي ما هو)
            var addPatient = new AddCenter
            {
                Name = registerOrganization.Name,
                Location = registerOrganization.Address,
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
                Role = UserRole.Center,
                Password = registerOrganization.Password,
                ConfirmPassword = registerOrganization.ConfirmPassword,
                Username = registerOrganization.Email!.Split('@')[0] + last4,

            };

            var patient = await _service.AddCenterAsync(addPatient);

            // 2️⃣ اعمل User
            var userId = await _accountService.Register(register);

            // 3️⃣ اربطهم
            var user = await _userManager.FindByIdAsync(userId);
            user!.CenterSSN = patient.SSN; // أو Id حسب عندك

            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                Message = "User registered successfully",
                PatientSSN = patient.SSN
            });
        }

        // ======================================================
        // ADD
        // ======================================================
        [HttpPost("AddCenter")]
        public async Task<IActionResult> AddCenter([FromForm] AddCenter dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.AddCenterAsync(dto);
                return CreatedAtAction(nameof(GetCenterById), new { ssn = result.SSN }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating center");
                return StatusCode(500, new { message = "Error occurred while creating center" });
            }
        }

        // ======================================================
        // GET BY ID
        // ======================================================
        [HttpGet("GetCenter/{ssn:guid}")]
        public async Task<IActionResult> GetCenterById(Guid ssn)
        {
            try
            {
                var result = await _service.GetCenterByIdAsync(ssn);

                if (result == null)
                    return NotFound(new { message = $"Center with SSN {ssn} not found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching center");
                return StatusCode(500, new { message = "Error occurred while fetching center" });
            }
        }

        // ======================================================
        // GET ALL
        // ======================================================
        [HttpGet("GetAllCenters")]
        public async Task<IActionResult> GetAllCenters()
        {
            try
            {
                var list = await _service.GetAllCentersAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching centers");
                return StatusCode(500, new { message = "Error occurred while fetching all centers" });
            }
        }

        // ======================================================
        // PAGED
        // ======================================================
        [HttpGet("GetPagedCenters")]
        public async Task<IActionResult> GetPagedCenters(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be > 0" });

            try
            {
                var (items, totalCount) = await _service.GetPagedCentersAsync(pageNumber, pageSize);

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching paged centers");
                return StatusCode(500, new { message = "Error occurred while fetching paged centers" });
            }
        }

        // ======================================================
        // UPDATE
        // ======================================================
        [HttpPut("UpdateCenter/{ssn:guid}")]
        public async Task<IActionResult> UpdateCenter(Guid ssn, [FromForm] UpdateCenter dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateCenterAsync(ssn, dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        // ======================================================
        // DELETE
        // ======================================================
        [HttpDelete("DeleteCenter/{ssn:guid}")]
        public async Task<IActionResult> DeleteCenter(Guid ssn)
        {
            try
            {
                var deleted = await _service.DeleteCenterAsync(ssn);

                if (!deleted)
                    return NotFound(new { message = $"Center with SSN {ssn} not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting center");
                return StatusCode(500, new { message = "Error occurred while deleting center" });
            }
        }

        // ======================================================
        // SPECIAL — Unjoined Therapies
        // ======================================================
        [HttpGet("GetCenterWithUnjoinedTherapies/{ssn:guid}")]
        public async Task<IActionResult> GetCenterWithUnjoinedTherapies(Guid ssn)
        {
            try
            {
                var result = await _service.GetOrganizationWithUNJoinedTherapiesAsync(ssn);

                if (result == null)
                    return NotFound(new { message = $"Center with SSN {ssn} not found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching center with unjoined therapies");
                return StatusCode(500, new { message = "Error occurred while fetching data" });
            }
        }

        // ======================================================
        // SPECIAL — Joined Therapies
        // ======================================================
        [HttpGet("GetCenterWithJoinedTherapies/{ssn:guid}")]
        public async Task<IActionResult> GetCenterWithJoinedTherapies(Guid ssn)
        {
            try
            {
                var result = await _service.GetOrganizationWithJoinedTherapiesAsync(ssn);

                if (result == null)
                    return NotFound(new { message = $"Center with SSN {ssn} not found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching center with joined therapies");
                return StatusCode(500, new { message = "Error occurred while fetching data" });
            }
        }
    }
}
