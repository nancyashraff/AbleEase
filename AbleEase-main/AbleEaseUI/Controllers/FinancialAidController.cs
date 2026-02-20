using AbleEaseCore.DTOs.FinancialAidDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace AbleEaseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialAidController : ControllerBase
    {
        private readonly IFinancialAidService _financialAidService;
        private readonly ILogger<FinancialAidController> _logger;

        public FinancialAidController(IFinancialAidService financialAidService, ILogger<FinancialAidController> logger)
        {
            _financialAidService = financialAidService;
            _logger = logger;
        }
        [HttpPost("AddFinancialAid")]
        [ProducesResponseType(typeof(GetFinancialAid), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> AddFinancialAid([FromBody] AddFinancialAid addFinancialAid)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var newAid = await _financialAidService.AddFinancialAidAsync(addFinancialAid);
                return CreatedAtAction(nameof(GetFinancialAidByID), new { id = newAid.Id }, newAid);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding financial aid.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("GetAllFinancialAids")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllFinancialAids()
        {
            var aids = await _financialAidService.GetAllFinancialAidsAsync();
            return Ok(aids);
        }

        [HttpGet("GetFinancialAidByID/{id:guid}")]
        [ProducesResponseType(typeof(GetFinancialAid), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetFinancialAidByID(Guid id)
        {
            var aid = await _financialAidService.GetFinancialAidByIDAsync(id);
            if (aid == null)
            {
                return NotFound(new { message = $"Financial Aid with ID {id} not found." });
            }
            return Ok(aid);
        }

        [HttpGet("GetPagedFinancialAids")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPagedFinancialAids([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _financialAidService.GetPagedFinancialAidsAsync(pageNumber, pageSize);

            Response.Headers.Add("X-Total-Count", result.totalCount.ToString());
            return Ok(result.FinancialAids);
        }

        [HttpPut("UpdateFinancialAid/{id:guid}")]
        [ProducesResponseType(typeof(GetFinancialAid), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> UpdateFinancialAid(Guid id, [FromBody] UpdateFinancialAid updateFinancialAid)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var updatedAid = await _financialAidService.UpdateFinancialAidAsync(id, updateFinancialAid);
                return Ok(updatedAid);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating financial aid with ID: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpDelete("DeleteFinancialAid/{id:guid}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeleteFinancialAid(Guid id)
        {
            var deleted = await _financialAidService.DeleteFinancialAidAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = $"Financial Aid with ID {id} not found." });
            }
            return NoContent();
        }

        [HttpGet("GetFinancialAidsByPatient/{patientSsn:guid}")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetFinancialAidsByPatient(Guid patientSsn)
        {
            var financialAids = await _financialAidService.GetFinancialAidsByPatientAsync(patientSsn);
            return Ok(financialAids);
        }

        [HttpGet("GetFinancialAidsByOrganization/{organizationSsn:guid}")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetFinancialAidsByOrganization(Guid organizationSsn)
        {
            var financialAids = await _financialAidService.GetFinancialAidsByOrganizationAsync(organizationSsn);
            return Ok(financialAids);
        }

        [HttpGet("GetFinancialAidsBySpecificProgram")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetFinancialAidsBySpecificProgram(
            [FromQuery] Guid organizationSSN,
            [FromQuery] int programId)
        {
            try
            {
                var financialAids = await _financialAidService.GetFinancialAidsBySpecificProgramAsync(organizationSSN, programId);

                if (financialAids == null)
                {
                    return Ok(financialAids);
                }

                return Ok(financialAids);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial aids by specific program.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("GetFinancialAidsByStatus/{status}")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetFinancialAidsByStatus(ApprovalStatus status)
        {
            var financialAids = await _financialAidService.GetFinancialAidsByStatusAsync(status);
            return Ok(financialAids);
        }

        [HttpGet("GetPendingFinancialAids")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPendingFinancialAids()
        {
            var financialAids = await _financialAidService.GetPendingFinancialAidsAsync();
            return Ok(financialAids);
        }

        [HttpGet("GetFinancialAidsByPatientAndProgram/{patientSsn:guid}/{organizationSSN:guid}/{programId:int}")]
        [ProducesResponseType(typeof(IEnumerable<GetFinancialAid>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetFinancialAid>>> GetFinancialAidsByPatientAndProgram(
            Guid patientSsn,
            Guid organizationSSN,
            int programId)
        {
            try
            {
                var financialAids = await _financialAidService.GetFinancialAidsByPatientAndProgramAsync(
                    patientSsn,
                    organizationSSN,
                    programId);
                return Ok(financialAids);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving financial aids for patient {PatientSSN} in program (Org SSN: {OrgSSN}, Program ID: {ProgramId})",
                    patientSsn, organizationSSN, programId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving financial aids" });
            }
        }
    }
}