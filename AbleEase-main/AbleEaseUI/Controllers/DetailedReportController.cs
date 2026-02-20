using AbleEaseCore.DTOs.DetailedReportDTOs;
using AbleEaseCore.IServices;
using AbleEaseCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class DetailedReportController : ControllerBase
    {
        private readonly IDetailedReportService _detailedService;
        private readonly ILogger<DetailedReportController> _logger;

        public DetailedReportController(IDetailedReportService detailedReportService, ILogger<DetailedReportController> logger)
        {
            _detailedService = detailedReportService;
            _logger = logger;
        }

        [HttpGet("detailed/caregiver-performance")]
        public async Task<ActionResult<CaregiverPerformanceReport>> GetCaregiverPerformanceReport()
        {
            try
            {
                var report = await _detailedService.GetCaregiverPerformanceReportAsync();
                return Ok(report);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("detailed/financial-aid-by-organization")]
        public async Task<ActionResult<FinancialAidByOrganizationReport>> GetFinancialAidByOrganization()
        {
            try
            {
                var report = await _detailedService.GetFinancialAidByOrganizationReportAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating financial aid by organization report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("detailed/patient-program-enrollment")]
        public async Task<ActionResult<PatientProgramEnrollmentReport>> GetPatientProgramEnrollment()
        {
            try
            {
                var report = await _detailedService.GetPatientProgramEnrollmentReportAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating patient program enrollment report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }
    }
}
