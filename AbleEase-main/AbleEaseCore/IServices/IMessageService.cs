using AbleEaseCore.DTOs.MessageDto;
using AbleEaseDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IMessageService
    {


        Task<OperationResult<bool>> SendJobApplicationAsync(SendMessage sendMessage);
        Task<OperationResult<bool>> SendFinancialAidApplicationAsync(SendMessage sendMessage);
        Task<OperationResult<bool>> SendFinancialAidResponseAsync(SendMessage sendMessage);
        Task<OperationResult<bool>> SendContactMessageAsync(SendMessage sendMessage);
        Task<OperationResult<bool>> SendOtherAsync(SendMessage sendMessage);
        Task<OperationResult<bool>> SaveJobProposalAsync(JobProposal jobProposal);

        Task<OperationResult<List<MessageDto>>> GetSentJobApplicationsAsync(Guid senderSSN);
        Task<OperationResult<List<MessageDto>>> GetSentFinancialAidApplicationsAsync(Guid senderSSN);
        Task<OperationResult<List<MessageDto>>> GetSentFinancialAidResponsesAsync(Guid senderSSN);
        Task<OperationResult<List<MessageDto>>> GetSentContactMessagesAsync(Guid senderSSN);
        Task<OperationResult<List<MessageDto>>> GetSentOthersAsync(Guid senderSSN);
        Task<OperationResult<List<MessageDto>>> GetSentJobProposalsAsync(Guid senderSSN);

        // --------------------- Retrieval by Receiver ----------------------
        Task<OperationResult<List<MessageDto>>> GetReceivedJobApplicationsAsync(Guid receiverSSN);
        Task<OperationResult<List<MessageDto>>> GetReceivedFinancialAidApplicationsAsync(Guid receiverSSN);
        Task<OperationResult<List<MessageDto>>> GetReceivedFinancialAidResponsesAsync(Guid receiverSSN);
        Task<OperationResult<List<MessageDto>>> GetReceivedContactMessagesAsync(Guid receiverSSN);
        Task<OperationResult<List<MessageDto>>> GetReceivedOthersAsync(Guid receiverSSN);

        // --------------------- Single Message ----------------------
        Task<OperationResult<MessageDto>> GetSentMessageByIdAsync(Guid senderSSN, int messageId);
        Task<OperationResult<MessageDto>> GetReceivedMessageByIdAsync(Guid receiverSSN, int messageId);

        // --------------------- Mark as Seen ----------------------
        Task<OperationResult<bool>> MarkAsSeenAsync(Guid receiverSSN, int messageId);
        Task<OperationResult<bool>> DeleteSentMessageAsync(Guid senderSSN, int messageId);

        Task<OperationResult<bool>> DeleteReceivedMessageAsync(Guid receiverSSN, int messageId);

        Task<OperationResult<bool>> DeleteJobProposalAsync(Guid senderSSN, int messageId);

        Task<OperationResult<List<MessageDto>>> GetAllSentJobProposalsAsync();




    }
}
