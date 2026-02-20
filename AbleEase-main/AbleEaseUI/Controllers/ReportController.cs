using AbleEaseCore.DTOs.ReportDTOs;
using AbleEaseCore.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpPost("AddReport")]
        public async Task<ActionResult<GetReport>> AddReport([FromBody] AddReport dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _reportService.AddReportAsync(dto);
                return CreatedAtAction(nameof(GetReport), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the report" });
            }
        }

        [HttpGet("GetReport/{id:guid}")]
        public async Task<ActionResult<GetReport>> GetReport(Guid id)
        {
            var report = await _reportService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound(new { message = $"Report with ID {id} not found" });

            return Ok(report);
        }

        [HttpGet("GetAllReports")]
        public async Task<ActionResult<IEnumerable<GetReport>>> GetAllReports()
        {
            try
            {
                var reports = await _reportService.GetAllReportsAsync();
                return Ok(reports);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving reports" });
            }
        }

        [HttpGet("GetPagedReports")]
        public async Task<ActionResult> GetPagedReports(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be greater than 0" });

            if (pageSize > 100)
                return BadRequest(new { message = "Page size cannot exceed 100" });

            try
            {
                var (reports, totalCount) = await _reportService.GetPagedReportsAsync(pageNumber, pageSize);

                return Ok(new
                {
                    data = reports,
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
                return StatusCode(500, new { message = "An error occurred while retrieving reports" });
            }
        }

        [HttpGet("GetReportsByPatient/{patientSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetReport>>> GetReportsByPatient(Guid patientSSN)
        {
            try
            {
                var reports = await _reportService.GetReportsByPatientAsync(patientSSN);
                return Ok(reports);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving reports" });
            }
        }

        [HttpGet("GetReportsByCaregiver/{caregiverSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetReport>>> GetReportsByCaregiver(Guid caregiverSSN)
        {
            try
            {
                var reports = await _reportService.GetReportsByCaregiverAsync(caregiverSSN);
                return Ok(reports);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving reports" });
            }
        }

        [HttpGet("GetReportsByProgram/{organizationSSN:guid}/{programId:int}")]
        public async Task<ActionResult<IEnumerable<GetReport>>> GetReportsByProgram(
            Guid organizationSSN,
            int programId)
        {
            try
            {
                var reports = await _reportService.GetReportsByProgramAsync(organizationSSN, programId);
                return Ok(reports);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving reports" });
            }
        }

        [HttpGet("GetReportsByOrganization/{organizationSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetReport>>> GetReportsByOrganization(Guid organizationSSN)
        {
            try
            {
                var reports = await _reportService.GetReportsByOrganizationAsync(organizationSSN);
                return Ok(reports);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving reports" });
            }
        }

        [HttpPut("UpdateReport/{id:guid}")]
        public async Task<ActionResult<GetReport>> UpdateReport(
            Guid id,
            [FromBody] UpdateReport dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _reportService.UpdateReportAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the report" });
            }
        }

        [HttpDelete("DeleteReport/{id:guid}")]
        public async Task<ActionResult> DeleteReport(Guid id)
        {
            try
            {
                var result = await _reportService.DeleteReportAsync(id);

                if (!result)
                    return NotFound(new { message = $"Report with ID {id} not found" });

                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the report" });
            }
        }
    }
}
