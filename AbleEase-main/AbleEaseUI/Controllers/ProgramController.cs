using AbleEaseCore.DTOs.ProgramDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgramController : ControllerBase
    {
        private readonly IProgramService _programService;
        private readonly ILogger<ProgramController> _logger;

        public ProgramController(IProgramService programService, ILogger<ProgramController> logger)
        {
            _programService = programService;
            _logger = logger;
        }

        // =====================================================
        // GET ALL PROGRAMS
        // =====================================================
        [HttpGet("Programs")]
        public async Task<IActionResult> GetAllPrograms()
        {
            var programs = await _programService.GetAllAsync();
            return Ok(programs);
        }

        // =====================================================
        // GET PROGRAM BY ID + ORG 
        // =====================================================
        [HttpGet("ProgramByID/{organizationSsn:guid}/{programId:int}")]
        public async Task<IActionResult> GetProgramById(Guid organizationSsn, int programId)
        {
            var program = await _programService.GetByIdAsync(organizationSsn, programId);
            if (program == null)
                return NotFound("Program not found");

            return Ok(program);
        }

        // =====================================================
        // GET PROGRAMS BY ORGANIZATION
        // =====================================================
        [HttpGet("OrganizationPrograms/{organizationSsn:guid}")]
        public async Task<IActionResult> GetProgramsByOrganization(Guid organizationSsn)
        {
            var programs = await _programService.GetByOrganizationAsync(organizationSsn);
            if (programs == null)
                return NotFound("No programs found for this organization");

            return Ok(programs);
        }

        // =====================================================
        // CREATE PROGRAM
        // =====================================================
        [HttpPost("AddProgram/{organizationSsn:guid}")]
        public async Task<IActionResult> CreateProgram(Guid organizationSsn, [FromForm] AddProgram programDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _programService.CreateProgramAsync(organizationSsn, programDto);
            return CreatedAtAction(nameof(GetProgramById),
                                   new { organizationSsn = created.OrganizationSSN, programId = created.Id },
                                   created);
        }

        // =====================================================
        // UPDATE PROGRAM
        // =====================================================
        [HttpPut("UpdateProgram/{organizationSsn:guid}/{programId:int}")]
        public async Task<IActionResult> UpdateProgram(Guid organizationSsn, int programId, [FromForm] UpdateProgram dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _programService.UpdateProgramAsync(organizationSsn, programId, dto);
            return Ok(updated);
        }

        // =====================================================
        // DELETE PROGRAM
        // =====================================================
        [HttpDelete("{organizationSsn:guid}/{programId:int}")]
        public async Task<IActionResult> DeleteProgram(Guid organizationSsn, int programId)
        {
            try
            {
                var result = await _programService.DeleteProgramAsync(organizationSsn, programId);

                if (!result)
                {
                    return NotFound(new { message = "Program not found" });
                }

                return Ok(new { message = "Program deleted successfully" });
            }
            catch (ProgramHasPatientsException ex)
            {
                return Conflict(new
                {
                    message = ex.Message,
                    organizationSSN = ex.OrganizationSSN,
                    programId = ex.ProgramId,
                    programName = ex.ProgramName,
                    patientCount = ex.PatientCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting program {ProgramId}", programId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while deleting the program" });
            }
        }

        // =====================================================
        // GET PATIENTS FOR PROGRAM
        // =====================================================
        [HttpGet("GetProgramPatients/{organizationSsn:guid}/{programId:int}")]
        public async Task<IActionResult> GetProgramPatients(Guid organizationSsn, int programId)
        {
            var patients = await _programService.GetPatientsForProgramAsync(organizationSsn, programId);
            if (patients == null)
                return NotFound("Program not found");

            return Ok(patients);
        }

        // =====================================================
        // GET PROGRAM + PATIENTS SUMMARY
        // =====================================================
        [HttpGet("GetProgramWithPatients/{organizationSsn:guid}/{programId:int}/summary")]
        public async Task<IActionResult> GetProgramWithPatients(Guid organizationSsn, int programId)
        {
            var program = await _programService.GetProgramWithPatientsAsync(organizationSsn, programId);
            if (program == null)
                return NotFound("Program not found");

            return Ok(program);
        }

        [HttpPost("AddPatientToProgram/{orgSsn:guid}/{programId:int}/{patientSsn:guid}")]
        public async Task<IActionResult> AddPatient(Guid orgSsn, int programId, Guid patientSsn)
        {
            try
            {

                var result = await _programService.AddPatientToProgramAsync(orgSsn, programId, patientSsn);

                if (!result)
                    return NotFound("Program or patient not found or an unhandled error occurred");

                return Ok("Patient added to program and caregiver assigned.");
            }
            catch (PatientAlreadyEnrolledException ex)
            {
                return Conflict(new
                {
                    message = ex.Message,
                    conflictingProgramId = ex.ConflictingProgramId,
                    conflictingProgramName = ex.ConflictingProgramName
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Returns 400 Bad Request with the message: "The patient is already in a program..."
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred during enrollment.");
            }
        }

        [HttpDelete("RemovePatientFromProgram/{orgSsn:guid}/{programId:int}/{patientSsn:guid}")]
        public async Task<IActionResult> RemovePatient(Guid orgSsn, int programId, Guid patientSsn)
        {
            var result = await _programService.RemovePatientFromProgramAsync(orgSsn, programId, patientSsn);

            if (!result)
                return NotFound("Program or patient not found");

            return Ok("Patient removed from program");
        }


    }
}
