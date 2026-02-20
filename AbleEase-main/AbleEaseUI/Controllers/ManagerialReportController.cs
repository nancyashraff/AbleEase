using AbleEaseAPI.Controllers;
using AbleEaseCore.DTOs.ManagerialReportDTOs;
using AbleEaseCore.IServices;
using AbleEaseCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ManagerialReportController : ControllerBase
    {
        private readonly IManagerialReportService _managerialService;
        private readonly ILogger<ManagerialReportController> _logger;

        public ManagerialReportController( IManagerialReportService managerialReportService , ILogger<ManagerialReportController> logger)
        {
            _managerialService = managerialReportService;
            _logger = logger;
        }
        [HttpGet("managerial/patient-statistics")]
        public async Task<ActionResult<PatientStatisticsDashboard>> GetPatientStatistics()
        {
            try
            {
                var stats = await _managerialService.GetPatientStatisticsDashboardAsync();
                return Ok(stats);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Error generating report" });
            }
        }
        
        [HttpGet("managerial/financial-overview")]
        public async Task<ActionResult<FinancialOverviewReport>> GetFinancialOverview()
        {
            try
            {
                var report = await _managerialService.GetFinancialOverviewReportAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating financial overview report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("managerial/caregiver-workload")]
        public async Task<ActionResult<CaregiverWorkloadStatistics>> GetCaregiverWorkload()
        {
            try
            {
                var report = await _managerialService.GetCaregiverWorkloadStatisticsAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating caregiver workload report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("managerial/program-enrollment")]
        public async Task<ActionResult<ProgramEnrollmentStatistics>> GetProgramEnrollment()
        {
            try
            {
                var report = await _managerialService.GetProgramEnrollmentStatisticsAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating program enrollment report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("managerial/payment-statistics")]
        public async Task<ActionResult<PaymentStatistics>> GetPaymentStatistics()
        {
            try
            {
                var report = await _managerialService.GetPaymentStatisticsAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating payment statistics report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("managerial/report-generation")]
        public async Task<ActionResult<ReportGenerationStatistics>> GetReportGeneration()
        {
            try
            {
                var report = await _managerialService.GetReportGenerationStatisticsAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating report generation statistics");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("managerial/organization-activity")]
        public async Task<ActionResult<OrganizationActivityOverview>> GetOrganizationActivity()
        {
            try
            {
                var report = await _managerialService.GetOrganizationActivityOverviewAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating organization activity report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }

        [HttpGet("managerial/medical-records")]
        public async Task<ActionResult<MedicalRecordsStatistics>> GetMedicalRecords()
        {
            try
            {
                var report = await _managerialService.GetMedicalRecordsStatisticsAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating medical records report");
                return StatusCode(500, new { message = "Error generating report" });
            }
        }
    }
}
