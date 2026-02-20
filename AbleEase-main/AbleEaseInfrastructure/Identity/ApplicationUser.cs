using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseInfrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public UserRole UserRole { get; set; }

        public string? Name { get; set; } 

        public string? PasswordResetToken { get; set; }

        
        public DateTime? PasswordResetTokenExpiry { get; set; }

        public List<RefreshToken>? refreshTokens { get; set; }

        public Guid? PatientSSN { get; set; }
        public Guid? OrganizationSSN { get; set; }
        public Guid? CenterSSN { get; set; }
        public Guid? CaregiverSSN { get; set; }
        public Guid? RelativeSSN { get; set; }
        

        



              


       
    }
}
