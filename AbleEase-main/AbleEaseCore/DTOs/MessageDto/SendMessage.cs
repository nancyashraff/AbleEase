using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.MessageDto
{
    public class SendMessage
    {


        [Required(ErrorMessage = "Sender SSn is required")]
        public Guid senderSSN { get; set; }


        [Required(ErrorMessage = "Receiver SSn is required")]
        public Guid receiverSSN { get; set; }

        [Required(ErrorMessage = "Message body is required")]

        public string? body { get; set; }

        [Required(ErrorMessage = "Subject body is required")]

        public string? subject { get; set; }






    }
}
