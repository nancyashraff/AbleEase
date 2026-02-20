using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.MessageDto
{
    public class MessageDto
    {
        public int MessageId { get; set; }
        public Guid SenderSSN { get; set; }
        public string? SenderName { get; set; }  
        public Guid ReceiverSSN { get; set; }
        public string? ReceiverName { get; set; } 
        public string? Body { get; set; }
        public string? Subject { get; set; }
        public MessageStatus MessageStatus { get; set; }
        public MessageType MessageType { get; set; }
        public DateTime SentDate { get; set; }
    }
}
