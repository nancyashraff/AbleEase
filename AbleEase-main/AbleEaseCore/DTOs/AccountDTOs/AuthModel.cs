using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AccountDTOs
{
    public class AuthModel
    {


        public Guid? ssn { get; set; } 
        public string? Message { get; set; }

        public  bool IsAuthenticated { get; set; }

        public string? Username { get; set; }
        public string? Email { get; set; }

        public UserRole role { get; set; }

        public string? Token { get; set; }

        [JsonIgnore]

        public string? RefreshToken { get; set; }

        public DateTime RefreshTokenExpiration { get; set; }

    }
}
