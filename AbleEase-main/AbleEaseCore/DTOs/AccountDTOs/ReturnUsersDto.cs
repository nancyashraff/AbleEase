using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AccountDTOs
{
    public class ReturnUsersDto
    {

        public Guid? ssn { get; set; }
        
        public string? username { get; set; }
        public string? name { get; set; }

        public UserRole? role { get; set; }  
    }
}
