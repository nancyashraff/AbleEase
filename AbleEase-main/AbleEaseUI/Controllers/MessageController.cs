using AbleEaseCore.DTOs.MessageDto;
using AbleEaseCore.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AbleEaseUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _service;
        private readonly ILogger<MessageController> _logger;

        public MessageController(IMessageService service, ILogger<MessageController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // ============================================================
        // SEND MESSAGES
        // ============================================================
        [HttpPost("send/job-application")]
        public async Task<IActionResult> SendJobApplication([FromBody] SendMessage dto)
        {
            _logger.LogInformation("Request: Send Job Application");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.SendJobApplicationAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending job application");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("send/financial-aid-application")]
        public async Task<IActionResult> SendFinancialAidApplication([FromBody] SendMessage dto)
        {
            _logger.LogInformation("Request: Send Financial Aid Application");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.SendFinancialAidApplicationAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending financial aid application");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("send/financial-aid-response")]
        public async Task<IActionResult> SendFinancialAidResponse([FromBody] SendMessage dto)
        {
            _logger.LogInformation("Request: Send Financial Aid Response");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.SendFinancialAidResponseAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending financial aid response");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("send/contact")]
        public async Task<IActionResult> SendContactMessage([FromBody] SendMessage dto)
        {
            _logger.LogInformation("Request: Send Contact Message");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.SendContactMessageAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending contact message");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("send/other")]
        public async Task<IActionResult> SendOther([FromBody] SendMessage dto)
        {
            _logger.LogInformation("Request: Send Other Message");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.SendOtherAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending other message");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("send/job-proposal")]
        public async Task<IActionResult> SendJobProposal([FromBody] JobProposal dto)
        {
            _logger.LogInformation("Request: Save Job Proposal");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.SaveJobProposalAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving job proposal");
                return StatusCode(500, ex.Message);
            }
        }

        // ============================================================
        // GET SENT MESSAGES
        // ============================================================
        [HttpGet("sent/{senderSSN}/job-applications")]
        public async Task<IActionResult> GetSentJobApplications(Guid senderSSN)
        {
            _logger.LogInformation("Request: Get Sent Job Applications for {SenderSSN}", senderSSN);

            try
            {
                var result = await _service.GetSentJobApplicationsAsync(senderSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent job applications");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("sent/{senderSSN}/financial-aid-applications")]
        public async Task<IActionResult> GetSentFinancialAidApplications(Guid senderSSN)
        {
            _logger.LogInformation("Request: Get Sent Financial Aid Applications for {SenderSSN}", senderSSN);

            try
            {
                var result = await _service.GetSentFinancialAidApplicationsAsync(senderSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent financial aid applications");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("sent/{senderSSN}/financial-aid-responses")]
        public async Task<IActionResult> GetSentFinancialAidResponses(Guid senderSSN)
        {
            _logger.LogInformation("Request: Get Sent Financial Aid Responses for {SenderSSN}", senderSSN);

            try
            {
                var result = await _service.GetSentFinancialAidResponsesAsync(senderSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent financial aid responses");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("sent/{senderSSN}/contact")]
        public async Task<IActionResult> GetSentContactMessages(Guid senderSSN)
        {
            _logger.LogInformation("Request: Get Sent Contact Messages for {SenderSSN}", senderSSN);

            try
            {
                var result = await _service.GetSentContactMessagesAsync(senderSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent contact messages");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("sent/{senderSSN}/others")]
        public async Task<IActionResult> GetSentOthers(Guid senderSSN)
        {
            _logger.LogInformation("Request: Get Sent Other Messages for {SenderSSN}", senderSSN);

            try
            {
                var result = await _service.GetSentOthersAsync(senderSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent other messages");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("sent/{senderSSN}/job-proposals")]
        public async Task<IActionResult> GetSentJobProposals(Guid senderSSN)
        {
            _logger.LogInformation("Request: Get Sent Job Proposals for {SenderSSN}", senderSSN);

            try
            {
                var result = await _service.GetSentJobProposalsAsync(senderSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent job proposals");
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet("sent/all-job-proposals")]
        public async Task<IActionResult> GetAllSentJobProposals()
        {
            _logger.LogInformation("Request: Get Sent Job Proposals ");

            try
            {
                var result = await _service.GetAllSentJobProposalsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent job proposals");
                return StatusCode(500, ex.Message);
            }
        }

        // ============================================================
        // GET RECEIVED MESSAGES
        // ============================================================
        [HttpGet("received/{receiverSSN}/job-applications")]
        public async Task<IActionResult> GetReceivedJobApplications(Guid receiverSSN)
        {
            _logger.LogInformation("Request: Get Received Job Applications for {ReceiverSSN}", receiverSSN);

            try
            {
                var result = await _service.GetReceivedJobApplicationsAsync(receiverSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving received job applications");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("received/{receiverSSN}/financial-aid-applications")]
        public async Task<IActionResult> GetReceivedFinancialAidApplications(Guid receiverSSN)
        {
            _logger.LogInformation("Request: Get Received Financial Aid Applications for {ReceiverSSN}", receiverSSN);

            try
            {
                var result = await _service.GetReceivedFinancialAidApplicationsAsync(receiverSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving received financial aid applications");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("received/{receiverSSN}/financial-aid-responses")]
        public async Task<IActionResult> GetReceivedFinancialAidResponses(Guid receiverSSN)
        {
            _logger.LogInformation("Request: Get Received Financial Aid Responses for {ReceiverSSN}", receiverSSN);

            try
            {
                var result = await _service.GetReceivedFinancialAidResponsesAsync(receiverSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving received financial aid responses");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("received/{receiverSSN}/contact")]
        public async Task<IActionResult> GetReceivedContactMessages(Guid receiverSSN)
        {
            _logger.LogInformation("Request: Get Received Contact Messages for {ReceiverSSN}", receiverSSN);

            try
            {
                var result = await _service.GetReceivedContactMessagesAsync(receiverSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving received contact messages");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("received/{receiverSSN}/others")]
        public async Task<IActionResult> GetReceivedOthers(Guid receiverSSN)
        {
            _logger.LogInformation("Request: Get Received Other Messages for {ReceiverSSN}", receiverSSN);

            try
            {
                var result = await _service.GetReceivedOthersAsync(receiverSSN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving received other messages");
                return StatusCode(500, ex.Message);
            }
        }

        // ============================================================
        // SINGLE MESSAGE BY ID
        // ============================================================
        [HttpGet("sent/{senderSSN}/message/{messageId}")]
        public async Task<IActionResult> GetSentMessageById(Guid senderSSN, int messageId)
        {
            _logger.LogInformation("Request: Get Sent Message by Id {MessageId} for Sender {SenderSSN}", messageId, senderSSN);

            try
            {
                var result = await _service.GetSentMessageByIdAsync(senderSSN, messageId);
                return result.Success ? Ok(result.Data) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sent message by id");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("received/{receiverSSN}/message/{messageId}")]
        public async Task<IActionResult> GetReceivedMessageById(Guid receiverSSN, int messageId)
        {
            _logger.LogInformation("Request: Get Received Message by Id {MessageId} for Receiver {ReceiverSSN}", messageId, receiverSSN);

            try
            {
                var result = await _service.GetReceivedMessageByIdAsync(receiverSSN, messageId);
                return result.Success ? Ok(result.Data) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving received message by id");
                return StatusCode(500, ex.Message);
            }
        }

        // ============================================================
        // MARK AS SEEN
        // ============================================================
        [HttpPut("received/{receiverSSN}/mark-seen/{messageId}")]
        public async Task<IActionResult> MarkAsSeen(Guid receiverSSN, int messageId)
        {
            _logger.LogInformation("Request: Mark Message as Seen {MessageId} for Receiver {ReceiverSSN}", messageId, receiverSSN);

            try
            {
                var result = await _service.MarkAsSeenAsync(receiverSSN, messageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message as seen");
                return StatusCode(500, ex.Message);
            }
        }

        // ============================================================
        // DELETE MESSAGES
        // ============================================================
        [HttpDelete("sent/{senderSSN}/delete/{messageId}")]
        public async Task<IActionResult> DeleteSentMessage(Guid senderSSN, int messageId)
        {
            _logger.LogInformation("Request: Delete Sent Message {MessageId} for Sender {SenderSSN}", messageId, senderSSN);

            try
            {
                var result = await _service.DeleteSentMessageAsync(senderSSN, messageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sent message");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("received/{receiverSSN}/delete/{messageId}")]
        public async Task<IActionResult> DeleteReceivedMessage(Guid receiverSSN, int messageId)
        {
            _logger.LogInformation("Request: Delete Received Message {MessageId} for Receiver {ReceiverSSN}", messageId, receiverSSN);

            try
            {
                var result = await _service.DeleteReceivedMessageAsync(receiverSSN, messageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting received message");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("sent/{senderSSN}/delete/job-proposal/{messageId}")]
        public async Task<IActionResult> DeleteJobProposal(Guid senderSSN, int messageId)
        {
            _logger.LogInformation("Request: Delete Job Proposal {MessageId} for Sender {SenderSSN}", messageId, senderSSN);

            try
            {
                var result = await _service.DeleteJobProposalAsync(senderSSN, messageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting job proposal");
                return StatusCode(500, ex.Message);
            }
        }
    }
}
