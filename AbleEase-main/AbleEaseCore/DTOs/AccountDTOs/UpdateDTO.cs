using AbleEaseDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.DTOs.AccountDTOs
{
    public class UpdateDTO
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; } // admin-only
    }
    public class AssignRoleDto { public UserRole Role { get; set; } }
    public class ImpersonationDto { public string Token { get; set; } = null!; public DateTime ExpiresAt { get; set; } }


}
