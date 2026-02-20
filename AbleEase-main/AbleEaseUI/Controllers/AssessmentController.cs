using AbleEaseCore.DTOs.AssessmentsDTOs;
using AbleEaseCore.IServices;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AbleEaseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssessmentController : ControllerBase
    {
        private readonly IAssessmentService _assessmentService;

        public AssessmentController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }
        [HttpPost("AddAssessment")]
        [ProducesResponseType(typeof(GetAssessment), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AddAssessment([FromBody] AddAssessment dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var assessment = await _assessmentService.AddAssessmentAsync(dto);
                return CreatedAtAction(nameof(GetAssessmentById), new
                {
                    orgSsn = assessment.ProgramOrganizationSSN,
                    programId = assessment.ProgramId,
                    assessmentId = assessment.Id
                }, assessment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred while creating the assessment.", details = ex.Message });
            }
        }

        [HttpGet("GetAssessmentById/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(typeof(GetAssessment), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetAssessmentById(Guid orgSsn, int programId, int assessmentId)
        {
            var assessment = await _assessmentService.GetAssessmentByIdAsync(orgSsn, programId, assessmentId);

            if (assessment == null)
                return NotFound($"Assessment ({orgSsn}, {programId}, {assessmentId}) not found.");

            return Ok(assessment);
        }

        [HttpGet("GetAssessmentsByProgram/{orgSsn:Guid}/{programId:int}")]
        [ProducesResponseType(typeof(IEnumerable<GetAssessment>), 200)]
        public async Task<IActionResult> GetAssessmentsByProgram(Guid orgSsn, int programId)
        {
            var assessments = await _assessmentService.GetAssessmentsByProgramAsync(orgSsn, programId);
            return Ok(assessments);
        }

        [HttpGet("GetAllAssessments")]
        [ProducesResponseType(typeof(IEnumerable<GetAssessment>), 200)]
        public async Task<IActionResult> GetAllAssessments()
        {
            var assessments = await _assessmentService.GetAllAssessmentsAsync();
            return Ok(assessments);
        }

        [HttpPut("UpdateAssessment/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(typeof(GetAssessment), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateAssessment(Guid orgSsn, int programId, int assessmentId, [FromBody] UpdateAssessment dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedAssessment = await _assessmentService.UpdateAssessmentAsync(orgSsn, programId, assessmentId, dto);
                return Ok(updatedAssessment);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Assessment ({orgSsn}, {programId}, {assessmentId}) not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred while updating the assessment.", details = ex.Message });
            }
        }

        [HttpDelete("DeleteAssessment/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteAssessment(Guid orgSsn, int programId, int assessmentId)
        {
            var success = await _assessmentService.DeleteAssessmentAsync(orgSsn, programId, assessmentId);

            if (!success)
                return NotFound($"Assessment ({orgSsn}, {programId}, {assessmentId}) not found.");

            return NoContent(); 
        }

        [HttpPost("AddAssessmentPatient")]
        [ProducesResponseType(typeof(GetAssessmentPatient), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AddAssessmentPatient([FromBody] AddAssessmentPatient dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var record = await _assessmentService.AddAssessmentPatientAsync(dto);
                // Return 201 Created
                return CreatedAtAction(nameof(GetAssessmentPatientById), new
                {
                    patientSsn = record.PatientSSN,
                    orgSsn = record.AssessmentProgramOrganizationSSN,
                    programId = record.AssessmentProgramId,
                    assessmentId = record.AssessmentId
                }, record);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred while adding the patient assessment record.", details = ex.Message });
            }
        }

        [HttpGet("GetAssessmentPatientById/{patientSsn:Guid}/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(typeof(GetAssessmentPatient), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetAssessmentPatientById(Guid patientSsn, Guid orgSsn, int programId, int assessmentId)
        {
            var record = await _assessmentService.GetAssessmentPatientByIdAsync(patientSsn, orgSsn, programId, assessmentId);

            if (record == null)
                return NotFound("AssessmentPatient record not found.");

            return Ok(record);
        }

        [HttpGet("GetAssessmentPatientsByPatient/{patientSsn:Guid}")]
        [ProducesResponseType(typeof(IEnumerable<GetAssessmentPatient>), 200)]
        public async Task<IActionResult> GetAssessmentPatientsByPatient(Guid patientSsn)
        {
            var records = await _assessmentService.GetAssessmentPatientsByPatientAsync(patientSsn);
            return Ok(records);
        }

        [HttpGet("GetAssessmentPatientsByAssessment/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(typeof(IEnumerable<GetAssessmentPatient>), 200)]
        public async Task<IActionResult> GetAssessmentPatientsByAssessment(Guid orgSsn, int programId, int assessmentId)
        {
            var records = await _assessmentService.GetAssessmentPatientsByAssessmentAsync(orgSsn, programId, assessmentId);
            return Ok(records);
        }

        [HttpPut("UpdateAssessmentPatient/{patientSsn:Guid}/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(typeof(GetAssessmentPatient), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateAssessmentPatient(Guid patientSsn, Guid orgSsn, int programId, int assessmentId, [FromBody] UpdateAssessmentPatient dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedRecord = await _assessmentService.UpdateAssessmentPatientAsync(patientSsn, orgSsn, programId, assessmentId, dto);
                return Ok(updatedRecord);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("AssessmentPatient record not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred while updating the patient assessment record.", details = ex.Message });
            }
        }

        [HttpDelete("DeleteAssessmentPatient/{patientSsn:Guid}/{orgSsn:Guid}/{programId:int}/{assessmentId:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteAssessmentPatient(Guid patientSsn, Guid orgSsn, int programId, int assessmentId)
        {
            var success = await _assessmentService.DeleteAssessmentPatientAsync(patientSsn, orgSsn, programId, assessmentId);

            if (!success)
                return NotFound("AssessmentPatient record not found.");

            return NoContent();
        }
    }
}