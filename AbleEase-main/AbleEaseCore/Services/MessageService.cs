using AbleEaseCore.DTOs.MessageDto;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using AbleEaseDomain.IRepositeries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class MessageService : IMessageService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<MessageService> _logger;

        public MessageService(IUnitOfWork uow, ILogger<MessageService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        // ============================================================
        // INTERNAL SEND LOGIC
        // ============================================================
        private async Task<OperationResult<bool>> SendInternalAsync(
            Guid senderSSN,
            Guid receiverSSN,
            string body,
            string subject,
            MessageType type,
            bool hasReceiverCopy = true)
        {
            _logger.LogInformation("Attempting to send message. Sender: {SenderSSN}, Receiver: {ReceiverSSN}, Type: {MessageType}", senderSSN, receiverSSN, type);

            if (senderSSN == Guid.Empty)
            {
                _logger.LogWarning("Invalid sender SSN.");
                return OperationResult<bool>.Fail("Invalid sender SSN.");
            }
            if (hasReceiverCopy && receiverSSN == Guid.Empty)
            {
                _logger.LogWarning("Invalid receiver SSN.");
                return OperationResult<bool>.Fail("Invalid receiver SSN.");
            }
            if (string.IsNullOrWhiteSpace(body))
            {
                _logger.LogWarning("Message body cannot be empty.");
                return OperationResult<bool>.Fail("Message body cannot be empty.");
            }

            try
            {
                var sentRepo = _uow.Repository<SentMessages>();
                int newSentId = (await sentRepo.GetQueryable()
                    .Where(m => m.SenderSSN == senderSSN)
                    .MaxAsync(m => (int?)m.Id) ?? 0) + 1;

                var sent = new SentMessages
                {
                    Id = newSentId,
                    SenderSSN = senderSSN,
                    ReceiverSSN = receiverSSN,
                    Body = body,
                    Subject = subject,
                    messageType = type,
                    messageStatus = MessageStatus.sent,
                    SentDate = DateTime.UtcNow
                };

                await sentRepo.AddAsync(sent);

                if (hasReceiverCopy)
                {
                    var recvRepo = _uow.Repository<ReceivedMessages>();
                    int newReceivedId = (await recvRepo.GetQueryable()
                        .Where(m => m.ReceivedSSN == receiverSSN)
                        .MaxAsync(m => (int?)m.Id) ?? 0) + 1;

                    var received = new ReceivedMessages
                    {
                        Id = newReceivedId,
                        SenderSSN = senderSSN,
                        ReceivedSSN = receiverSSN,
                        Body = body,
                        Subject = subject,
                        messageType = type,
                        messageStatus = MessageStatus.unread,
                        SentDate = sent.SentDate
                    };

                    await recvRepo.AddAsync(received);
                }

                await _uow.SaveChangesAsync();

                _logger.LogInformation("Message sent successfully. Sender: {SenderSSN}, Receiver: {ReceiverSSN}, Type: {MessageType}", senderSSN, receiverSSN, type);
                return OperationResult<bool>.SuccessResult(true, "Message sent successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send message. Sender: {SenderSSN}, Receiver: {ReceiverSSN}, Type: {MessageType}", senderSSN, receiverSSN, type);
                return OperationResult<bool>.Fail($"Failed to send message: {ex.Message}");
            }
        }

        // ============================================================
        // SEND METHODS
        // ============================================================
        public Task<OperationResult<bool>> SendJobApplicationAsync(SendMessage sendMessage)
            => SendInternalAsync(sendMessage.senderSSN, sendMessage.receiverSSN, sendMessage.body!, sendMessage.subject!, MessageType.JobApplication);

        public Task<OperationResult<bool>> SendFinancialAidApplicationAsync(SendMessage sendMessage)
            => SendInternalAsync(sendMessage.senderSSN, sendMessage.receiverSSN, sendMessage.body!, sendMessage.subject!, MessageType.FinancialAidApplication);

        public Task<OperationResult<bool>> SendFinancialAidResponseAsync(SendMessage sendMessage)
            => SendInternalAsync(sendMessage.senderSSN, sendMessage.receiverSSN, sendMessage.body!, sendMessage.subject!, MessageType.FinancialAidResponse);

        public Task<OperationResult<bool>> SendContactMessageAsync(SendMessage sendMessage)
            => SendInternalAsync(sendMessage.senderSSN, sendMessage.receiverSSN, sendMessage.body!, sendMessage.subject!, MessageType.Contact);

        public Task<OperationResult<bool>> SendOtherAsync(SendMessage sendMessage)
            => SendInternalAsync(sendMessage.senderSSN, sendMessage.receiverSSN, sendMessage.body!, sendMessage.subject!, MessageType.Other);

        public async Task<OperationResult<bool>> SaveJobProposalAsync(JobProposal proposal)
            => await SendInternalAsync(proposal.senderSSN, Guid.Empty, proposal.body!, proposal.subject!, MessageType.JobProposal, hasReceiverCopy: false);

        // ============================================================
        // RETRIEVAL HELPERS
        // ============================================================
        private async Task<List<MessageDto>> MapSentMessagesAsync(Guid senderSSN, MessageType? type = null)
        {
            var sentRepo = _uow.Repository<SentMessages>();
            var usersRepo = _uow.Repository<User>();

            var query = sentRepo.GetQueryable().Where(m => m.SenderSSN == senderSSN);

            if (type != null)
                query = query.Where(m => m.messageType == type);

            var messages = await query.OrderByDescending(m => m.SentDate).ToListAsync();

            return messages.Select(m => new MessageDto
            {
                MessageId = m.Id,
                SenderSSN = m.SenderSSN,
                SenderName = usersRepo.GetQueryable().Where(u => u.SSN == m.SenderSSN)
                                                    .Select(u => u.Name).FirstOrDefault(),
                ReceiverSSN = m.ReceiverSSN,
                ReceiverName = usersRepo.GetQueryable().Where(u => u.SSN == m.ReceiverSSN)
                                                      .Select(u => u.Name).FirstOrDefault(),
                Body = m.Body,
                Subject = m.Subject,
                MessageStatus = m.messageStatus,
                MessageType = m.messageType,
                SentDate = m.SentDate
            }).ToList();
        }


        private async Task<List<MessageDto>> MapSentMessagesAllAsync(MessageType? type = null)
        {
            var sentRepo = _uow.Repository<SentMessages>();
            var usersRepo = _uow.Repository<User>();

            var query = sentRepo.GetQueryable().Where(m => m.messageType == type);

            

            var messages = await query.OrderByDescending(m => m.SentDate).ToListAsync();

            return messages.Select(m => new MessageDto
            {
                MessageId = m.Id,
                SenderSSN = m.SenderSSN,
                SenderName = usersRepo.GetQueryable().Where(u => u.SSN == m.SenderSSN)
                                                    .Select(u => u.Name).FirstOrDefault(),
                ReceiverSSN = m.ReceiverSSN,
                ReceiverName = usersRepo.GetQueryable().Where(u => u.SSN == m.ReceiverSSN)
                                                      .Select(u => u.Name).FirstOrDefault(),
                Body = m.Body,
                Subject = m.Subject,
                MessageStatus = m.messageStatus,
                MessageType = m.messageType,
                SentDate = m.SentDate
            }).ToList();
        }

        private async Task<List<MessageDto>> MapReceivedMessagesAsync(Guid receiverSSN, MessageType? type = null)
        {
            var recvRepo = _uow.Repository<ReceivedMessages>();
            var usersRepo = _uow.Repository<User>();

            var query = recvRepo.GetQueryable().Where(m => m.ReceivedSSN == receiverSSN);

            if (type != null)
                query = query.Where(m => m.messageType == type);

            var messages = await query.OrderByDescending(m => m.SentDate).ToListAsync();

            return messages.Select(m => new MessageDto
            {
                MessageId = m.Id,
                SenderSSN = m.SenderSSN,
                SenderName = usersRepo.GetQueryable().Where(u => u.SSN == m.SenderSSN)
                                                    .Select(u => u.Name).FirstOrDefault(),
                ReceiverSSN = m.ReceivedSSN,
                ReceiverName = usersRepo.GetQueryable().Where(u => u.SSN == m.ReceivedSSN)
                                                      .Select(u => u.Name).FirstOrDefault(),
                Body = m.Body,
                Subject = m.Subject,
                MessageStatus = m.messageStatus,
                MessageType = m.messageType,
                SentDate = m.SentDate
            }).ToList();
        }

        // ============================================================
        // SENT RETRIEVAL
        // ============================================================
        public Task<OperationResult<List<MessageDto>>> GetSentJobApplicationsAsync(Guid senderSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAsync(senderSSN, MessageType.JobApplication).Result));

        public Task<OperationResult<List<MessageDto>>> GetSentFinancialAidApplicationsAsync(Guid senderSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAsync(senderSSN, MessageType.FinancialAidApplication).Result));

        public Task<OperationResult<List<MessageDto>>> GetSentFinancialAidResponsesAsync(Guid senderSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAsync(senderSSN, MessageType.FinancialAidResponse).Result));

        public Task<OperationResult<List<MessageDto>>> GetSentContactMessagesAsync(Guid senderSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAsync(senderSSN, MessageType.Contact).Result));

        public Task<OperationResult<List<MessageDto>>> GetSentOthersAsync(Guid senderSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAsync(senderSSN, MessageType.Other).Result));

        public Task<OperationResult<List<MessageDto>>> GetSentJobProposalsAsync(Guid senderSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAsync(senderSSN, MessageType.JobProposal).Result));

        public Task<OperationResult<List<MessageDto>>> GetAllSentJobProposalsAsync()
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapSentMessagesAllAsync( MessageType.JobProposal).Result));

        // ============================================================
        // RECEIVED RETRIEVAL
        // ============================================================
        public Task<OperationResult<List<MessageDto>>> GetReceivedJobApplicationsAsync(Guid receiverSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapReceivedMessagesAsync(receiverSSN, MessageType.JobApplication).Result));

        public Task<OperationResult<List<MessageDto>>> GetReceivedFinancialAidApplicationsAsync(Guid receiverSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapReceivedMessagesAsync(receiverSSN, MessageType.FinancialAidApplication).Result));

        public Task<OperationResult<List<MessageDto>>> GetReceivedFinancialAidResponsesAsync(Guid receiverSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapReceivedMessagesAsync(receiverSSN, MessageType.FinancialAidResponse).Result));

        public Task<OperationResult<List<MessageDto>>> GetReceivedContactMessagesAsync(Guid receiverSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapReceivedMessagesAsync(receiverSSN, MessageType.Contact).Result));

        public Task<OperationResult<List<MessageDto>>> GetReceivedOthersAsync(Guid receiverSSN)
            => Task.FromResult(OperationResult<List<MessageDto>>.SuccessResult(MapReceivedMessagesAsync(receiverSSN, MessageType.Other).Result));

        // ============================================================
        // SINGLE MESSAGE
        // ============================================================
        public async Task<OperationResult<MessageDto>> GetSentMessageByIdAsync(Guid senderSSN, int messageId)
        {
            var repo = _uow.Repository<SentMessages>();
            var message = await repo.GetQueryable()
                .FirstOrDefaultAsync(m => m.SenderSSN == senderSSN && m.Id == messageId);
            var usersRepo = _uow.Repository<User>();

            if (message == null)
            {
                _logger.LogWarning("Sent message not found. Sender: {SenderSSN}, Id: {MessageId}", senderSSN, messageId);
                return OperationResult<MessageDto>.Fail("Message not found.");
            }

            _logger.LogInformation("Retrieved sent message. Sender: {SenderSSN}, Id: {MessageId}", senderSSN, messageId);
            return OperationResult<MessageDto>.SuccessResult(new MessageDto
            {
                SenderSSN = message.SenderSSN,
                ReceiverSSN = message.ReceiverSSN,
                SenderName = usersRepo.GetQueryable().Where(u => u.SSN == message.SenderSSN)
                                                    .Select(u => u.Name).FirstOrDefault(),
                Body = message.Body,
                ReceiverName = usersRepo.GetQueryable().Where(u => u.SSN == message.ReceiverSSN).Select(u => u.Name).FirstOrDefault(),


                Subject = message.Subject,
                MessageStatus = message.messageStatus,
                MessageType = message.messageType,
                SentDate = message.SentDate,
                MessageId = message.Id
            });
        }

        public async Task<OperationResult<MessageDto>> GetReceivedMessageByIdAsync(Guid receiverSSN, int messageId)
        {
            var repo = _uow.Repository<ReceivedMessages>();
            var message = await repo.GetQueryable()
                .FirstOrDefaultAsync(m => m.ReceivedSSN == receiverSSN && m.Id == messageId);

            var usersRepo = _uow.Repository<User>();


            if (message == null)
            {
                _logger.LogWarning("Received message not found. Receiver: {ReceiverSSN}, Id: {MessageId}", receiverSSN, messageId);
                return OperationResult<MessageDto>.Fail("Message not found.");
            }

            _logger.LogInformation("Retrieved received message. Receiver: {ReceiverSSN}, Id: {MessageId}", receiverSSN, messageId);
            return OperationResult<MessageDto>.SuccessResult(new MessageDto
            {
                SenderSSN = message.SenderSSN,
                ReceiverSSN = message.ReceivedSSN,
                SenderName = usersRepo.GetQueryable().Where(u => u.SSN == message.SenderSSN)
                                                    .Select(u => u.Name).FirstOrDefault(),
                Body = message.Body,
                ReceiverName = usersRepo.GetQueryable().Where(u => u.SSN == message.ReceivedSSN).Select(u => u.Name).FirstOrDefault(),
                Subject = message.Subject,
                MessageStatus = message.messageStatus,
                MessageType = message.messageType,
                SentDate = message.SentDate,
                MessageId = message.Id
            });
        }

        // ============================================================
        // MARK AS SEEN
        // ============================================================
        public async Task<OperationResult<bool>> MarkAsSeenAsync(Guid receiverSSN, int messageId)
        {
            var repo = _uow.Repository<ReceivedMessages>();
            var message = await repo.GetQueryable()
                .FirstOrDefaultAsync(m => m.ReceivedSSN == receiverSSN && m.Id == messageId);

            if (message == null)
            {
                _logger.LogWarning("Cannot mark message as seen. Message not found. Receiver: {ReceiverSSN}, Id: {MessageId}", receiverSSN, messageId);
                return OperationResult<bool>.Fail("Message not found.");
            }

            if (message.messageStatus != MessageStatus.seen)
                message.messageStatus = MessageStatus.seen;

            await repo.UpdateAsync(message);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Message marked as seen. Receiver: {ReceiverSSN}, Id: {MessageId}", receiverSSN, messageId);
            return OperationResult<bool>.SuccessResult(true, "Message marked as seen.");
        }

        // ============================================================
        // DELETE METHODS
        // ============================================================
        public async Task<OperationResult<bool>> DeleteSentMessageAsync(Guid senderSSN, int messageId)
        {
            var repo = _uow.Repository<SentMessages>();
            var message = await repo.GetQueryable()
                .FirstOrDefaultAsync(m => m.SenderSSN == senderSSN && m.Id == messageId);

            if (message == null)
            {
                _logger.LogWarning("Sent message not found. Sender: {SenderSSN}, Id: {MessageId}", senderSSN, messageId);
                return OperationResult<bool>.Fail("Sent message not found.");
            }

            await repo.DeleteAsync(message);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Sent message deleted successfully. Sender: {SenderSSN}, Id: {MessageId}", senderSSN, messageId);
            return OperationResult<bool>.SuccessResult(true, "Sent message deleted successfully.");
        }

        public async Task<OperationResult<bool>> DeleteReceivedMessageAsync(Guid receiverSSN, int messageId)
        {
            var repo = _uow.Repository<ReceivedMessages>();
            var message = await repo.GetQueryable()
                .FirstOrDefaultAsync(m => m.ReceivedSSN == receiverSSN && m.Id == messageId);

            if (message == null)
            {
                _logger.LogWarning("Received message not found. Receiver: {ReceiverSSN}, Id: {MessageId}", receiverSSN, messageId);
                return OperationResult<bool>.Fail("Received message not found.");
            }

            await repo.DeleteAsync(message);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Received message deleted successfully. Receiver: {ReceiverSSN}, Id: {MessageId}", receiverSSN, messageId);
            return OperationResult<bool>.SuccessResult(true, "Received message deleted successfully.");
        }

        public async Task<OperationResult<bool>> DeleteJobProposalAsync(Guid senderSSN, int messageId)
        {
            var repo = _uow.Repository<SentMessages>();
            var message = await repo.GetQueryable()
                .FirstOrDefaultAsync(m => m.SenderSSN == senderSSN && m.Id == messageId && m.messageType == MessageType.JobProposal);

            if (message == null)
            {
                _logger.LogWarning("Job proposal not found. Sender: {SenderSSN}, Id: {MessageId}", senderSSN, messageId);
                return OperationResult<bool>.Fail("Job proposal not found.");
            }

            await repo.DeleteAsync(message);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("Job proposal deleted successfully. Sender: {SenderSSN}, Id: {MessageId}", senderSSN, messageId);
            return OperationResult<bool>.SuccessResult(true, "Job proposal deleted successfully.");
        }
    }
}
