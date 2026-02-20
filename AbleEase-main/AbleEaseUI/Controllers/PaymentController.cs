using AbleEaseCore.DTOs.PaymentDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Enums;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AbleEaseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("GetAllPayments")]
        [ProducesResponseType(typeof(IEnumerable<GetPayment>), 200)]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }

        [HttpGet("GetPaymentById/{id:guid}")]
        [ProducesResponseType(typeof(GetPayment), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetPaymentById(Guid id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null)
            {
                return NotFound($"Payment with ID {id} not found.");
            }
            return Ok(payment);
        }

        [HttpGet("GetPaymentByPatient/{patientSsn:guid}")]
        [ProducesResponseType(typeof(IEnumerable<GetPayment>), 200)]
        public async Task<IActionResult> GetPaymentByPatient(Guid patientSsn)
        {
            var payments = await _paymentService.GetPaymentsByPatientAsync(patientSsn);
            return Ok(payments);
        }

        [HttpPost("AddPayment")]
        [ProducesResponseType(typeof(GetPayment), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AddPayment([FromBody] AddPayment addPayment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdPayment = await _paymentService.AddPaymentAsync(addPayment);
                return CreatedAtAction(nameof(GetPaymentById), new { id = createdPayment.Id }, createdPayment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("UpdatePayment/{id:guid}")]
        [ProducesResponseType(typeof(GetPayment), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdatePayment(Guid id, [FromBody] UpdatePayment updatePayment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var updatedPayment = await _paymentService.UpdatePaymentAsync(id, updatePayment);
                return Ok(updatedPayment);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Payment with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("DeletePayment/{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeletePayment(Guid id)
        {
            try
            {
                var isDeleted = await _paymentService.DeletePaymentAsync(id);
                if (!isDeleted)
                {
                    return NotFound($"Payment with ID {id} not found.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}