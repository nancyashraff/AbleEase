using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    using AbleEaseCore.DTOs.PhysicalTherapyDTOs;
    using AbleEaseCore.IServices;
    using Microsoft.AspNetCore.Mvc;

    namespace AbleEaseUI.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class TherapyController : ControllerBase
        {
            private readonly ITherapyService _service;
            private readonly ILogger<TherapyController> _logger;

            public TherapyController(ITherapyService service, ILogger<TherapyController> logger)
            {
                _service = service;
                _logger = logger;
            }

            // ============================
            // Add Therapy
            // ============================
            [HttpPost("add")]
            public async Task<IActionResult> Add( [FromForm] AddTherapy dto)
            {
                _logger.LogInformation("Request: Add Therapy");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var result = await _service.CreateTherapyAsync(dto);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error adding therapy");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Update Therapy
            // ============================
            [HttpPut("update")]
            public async Task<IActionResult> Update( [FromForm] UpdateTherapy dto)
            {
                _logger.LogInformation("Request: Update Therapy");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    var result = await _service.UpdateTherapyAsync(dto);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating therapy");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Get All Therapies
            // ============================
            [HttpGet("all")]
            public async Task<IActionResult> GetAll()
            {
                _logger.LogInformation("Request: Get all therapies");

                try
                {
                    var result = await _service.GetAllAsync();
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching therapies");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Get Therapy By Id
            // ============================
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(Guid id)
            {
                _logger.LogInformation($"Request: Get Therapy {id}");

                try
                {
                    var result = await _service.GetByIdAsync(id);
                    return result is null ? NotFound("Therapy not found") : Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching therapy");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Delete Therapy
            // ============================
            [HttpDelete("delete/{id}")]
            public async Task<IActionResult> Delete(Guid id)
            {
                _logger.LogInformation($"Request: Delete Therapy {id}");

                try
                {
                    var done = await _service.DeleteTherapyAsync(id);
                    return done ? Ok("Deleted Successfully") : NotFound("Therapy not found");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting therapy");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Therapies Joined with Center
            // ============================
            [HttpGet("center/{centerId}/joined")]
            public async Task<IActionResult> GetCenterJoined(Guid centerId)
            {
                _logger.LogInformation($"Request: Get joined therapies for center {centerId}");

                try
                {
                    var result = await _service.GetCenterJoinedTherapies(centerId);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching joined therapies");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Therapies NOT Joined with Center
            // ============================
            [HttpGet("center/{centerId}/unjoined")]
            public async Task<IActionResult> GetCenterUnJoined(Guid centerId)
            {
                _logger.LogInformation($"Request: Get unjoined therapies for center {centerId}");

                try
                {
                    var result = await _service.GetCenterUnJoinedTherapies(centerId);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching unjoined therapies");
                    return StatusCode(500, ex.Message);
                }
            }

            // ============================
            // Get Patient Therapies
            // ============================
            [HttpGet("patient/{patientSSN}")]
            public async Task<IActionResult> GetPatientTherapies(Guid patientSSN)
            {
                _logger.LogInformation($"Request: Get therapies for patient {patientSSN}");

                try
                {
                    var result = await _service.GetPatientTherapies(patientSSN);
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching patient therapies");
                    return StatusCode(500, ex.Message);
                }
            }
        }
    }

}
