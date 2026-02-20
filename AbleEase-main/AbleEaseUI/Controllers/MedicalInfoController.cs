using AbleEaseCore.DTOs.MedicalInfoDTOs;
using AbleEaseCore.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicalInfoController : ControllerBase
    {
        private readonly IMedicalInfoService _medicalInfoService;

        public MedicalInfoController(IMedicalInfoService medicalInfoService)
        {
            _medicalInfoService = medicalInfoService;
        }

        [HttpPost("AddMedicalInfo")]
        public async Task<ActionResult<GetMedicalInfo>> AddMedicalInfo([FromBody] AddMedicalInfo dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _medicalInfoService.AddMedicalInfoAsync(dto);
                return CreatedAtAction(
                    nameof(GetMedicalInfo),
                    new { patientSSN = result.PatientSSN, id = result.Id },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the medical info" });
            }
        }


        [HttpGet("GetMedicalInfo/{patientSSN:guid}/{id:int}")]
        public async Task<ActionResult<GetMedicalInfo>> GetMedicalInfo(Guid patientSSN, int id)
        {
            var medicalInfo = await _medicalInfoService.GetMedicalInfoByIdAsync(patientSSN, id);

            if (medicalInfo == null)
                return NotFound(new { message = $"MedicalInfo not found for Patient {patientSSN} with Id {id}" });

            return Ok(medicalInfo);
        }

        [HttpGet("GetAllMedicalInfos")]
        public async Task<ActionResult<IEnumerable<GetMedicalInfo>>> GetAllMedicalInfos()
        {
            try
            {
                var medicalInfos = await _medicalInfoService.GetAllMedicalInfosAsync();
                return Ok(medicalInfos);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving medical infos" });
            }
        }

        [HttpGet("GetPagedMedicalInfos")]
        public async Task<ActionResult> GetPagedMedicalInfos(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { message = "Page number and page size must be greater than 0" });

            if (pageSize > 100)
                return BadRequest(new { message = "Page size cannot exceed 100" });

            try
            {
                var (medicalInfos, totalCount) = await _medicalInfoService
                    .GetPagedMedicalInfosAsync(pageNumber, pageSize);

                return Ok(new
                {
                    data = medicalInfos,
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
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(500, new { message = "An error occurred while retrieving medical infos" });
            }
        }


        [HttpGet("GetMedicalInfosByPatient/{patientSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetMedicalInfo>>> GetMedicalInfosByPatient(Guid patientSSN)
        {
            try
            {
                var medicalInfos = await _medicalInfoService.GetMedicalInfosByPatientAsync(patientSSN);
                return Ok(medicalInfos);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving medical infos" });
            }
        }


        [HttpGet("GetMedicalInfosByRelative/{relativeSSN:guid}")]
        public async Task<ActionResult<IEnumerable<GetMedicalInfo>>> GetMedicalInfosByRelative(Guid relativeSSN)
        {
            try
            {
                var medicalInfos = await _medicalInfoService.GetMedicalInfosByRelativeAsync(relativeSSN);
                return Ok(medicalInfos);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving medical infos" });
            }
        }

        [HttpPut("UpdateMedicalInfo/{patientSSN:guid}/{id:int}")]
        public async Task<ActionResult<GetMedicalInfo>> UpdateMedicalInfo(
            Guid patientSSN,
            int id,
            [FromBody] UpdateMedicalInfo dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _medicalInfoService.UpdateMedicalInfoAsync(patientSSN, id, dto);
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
                return StatusCode(500, new { message = "An error occurred while updating the medical info" });
            }
        }

        [HttpDelete("DeleteMedicalInfo/{patientSSN:guid}/{id:int}")]
        public async Task<ActionResult> DeleteMedicalInfo(Guid patientSSN, int id)
        {
            try
            {
                var result = await _medicalInfoService.DeleteMedicalInfoAsync(patientSSN, id);

                if (!result)
                    return NotFound(new { message = $"MedicalInfo not found for Patient {patientSSN} with Id {id}" });

                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the medical info" });
            }
        }
    }
}
