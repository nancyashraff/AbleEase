using AbleEaseCore.DTOs.PatientWorksDto;
using AbleEaseCore.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientWorkController : ControllerBase
    {
        private readonly IPatientWorkService _service;
        private readonly ILogger<PatientWorkController> _logger;

        public PatientWorkController(IPatientWorkService service, ILogger<PatientWorkController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ======================================================
        // ADD
        // ======================================================
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPatientWork dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Request: Add PatientWork");
                await _service.AddAsync(dto);
                return Ok(new
                {
                    message = "Added Successfully"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding PatientWork");
                return StatusCode(500, new { message = "An error occurred while adding patient work" });
            }
        }

        // ======================================================
        // GET ALL
        // ======================================================
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all PatientWork");
                return StatusCode(500, new { message = "Error occurred while fetching data" });
            }
        }

        // ======================================================
        // UPDATE
        // ======================================================
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] AddPatientWork dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Request: update PatientWork");
                await _service.UpdateAsync(dto);
                return Ok("Updated Successfully");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating PatientWork");
                return StatusCode(500, new { message = "An error occurred while updating patient work" });
            }
        }

        // ======================================================
        // GET BY PATIENT
        // ======================================================
        [HttpGet("GetBy-patient/{patientSSN}")]
        public async Task<IActionResult> GetByPatient(Guid patientSSN)
        {
            try
            {
                var result = await _service.GetByPatientAsync(patientSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching PatientWork by patient");
                return StatusCode(500, new { message = "Error occurred while fetching data" });
            }
        }

        // ======================================================
        // DELETE
        // ======================================================
        [HttpDelete("Delete/{patientSSN}/{organizationSSN}")]
        public async Task<IActionResult> Delete(Guid patientSSN, Guid organizationSSN)
        {
            try
            {
                await _service.DeleteAsync(patientSSN, organizationSSN);
                return Ok("Deleted Successfully");
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting PatientWork");
                return StatusCode(500, new { message = "Error occurred while deleting record" });
            }
        }

        // ======================================================
        // GET PATIENTS BY ORGANIZATION
        // ======================================================
        [HttpGet("organization/{organizationSSN}/patients")]
        public async Task<IActionResult> GetPatientsForOrganization(Guid organizationSSN)
        {
            try
            {
                var patients = await _service.GetPatientsByOrganizationAsync(organizationSSN);
                return Ok(patients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching patients of organization");
                return StatusCode(500, new { message = "Error occurred while fetching data" });
            }
        }
    }
}
