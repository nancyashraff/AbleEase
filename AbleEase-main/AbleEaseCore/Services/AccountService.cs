using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.IServices;
using AbleEaseDomain.Entities;
using AbleEaseDomain.Enums;
using AbleEaseInfrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens.Experimental;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AccountService> _logger;
        private readonly IEmailService _emailService;

        public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService, ILogger<AccountService> logger, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _logger = logger;
            _emailService = emailService;
        }

        public async Task<AuthModel> Login(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);


           

            if(user == null || ! await _userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                return new AuthModel
                {
                    Message = "Wrong Email or Password",
                    IsAuthenticated = false


                };



            }

            Guid? ssn = null;

            if(user.PatientSSN != null)
            {
                ssn = user.PatientSSN;
            }

            if(user.OrganizationSSN != null)
            {

                ssn = user.OrganizationSSN;
            }

            if(user.RelativeSSN !=  null)
            {
                ssn = user.RelativeSSN;

            }

            if(user.CaregiverSSN != null)
            {
                ssn = user.CaregiverSSN;

            }

            if(user.CenterSSN != null)
            {
                ssn = user.CenterSSN;
            }



            var model =  new AuthModel
            {
                Token = await _tokenService.GenerateToken(user),
                Email = user.Email,
                Username = user.UserName,
                IsAuthenticated = true,
                ssn = ssn,
                

                role = user.UserRole,





            };

            if(user.refreshTokens!.Any( t => t.IsActive) )
            {

                var refreshToken = user.refreshTokens!.FirstOrDefault(t => t.IsActive);

                model.RefreshToken = refreshToken!.Token;

                model.RefreshTokenExpiration = refreshToken.ExpiresOn;
             

              





            }
            else
            {
                var refreshToken = GenerateRefreshToken();
                user.refreshTokens.Add(refreshToken!);
                await _userManager.UpdateAsync(user);

                model.RefreshToken = refreshToken!.Token;

                model.RefreshTokenExpiration = refreshToken.ExpiresOn;

            }

            return model;
            



        }

        public async Task<IEnumerable<ReturnUsersDto>> GetAllUsernames()
        {

            var users = await _userManager.Users.ToListAsync();

            var newusers = new List<ReturnUsersDto>();


            foreach (var user in users) {
                var ret = new ReturnUsersDto();

                if (user.PatientSSN != null)
                {
                    ret.ssn = user.PatientSSN;

                }
                else if (user.OrganizationSSN != null)
                {
                    ret.ssn = user.OrganizationSSN;

                }
                else if (user.CenterSSN != null)
                {
                    ret.ssn = user.CenterSSN;
                } else if (user.CaregiverSSN != null)

                {
                    ret.ssn = user.CaregiverSSN;
                } else if (user.RelativeSSN != null)

                {
                    ret.ssn = user.RelativeSSN;
                } else
                {
                    ret.ssn = null;
                }

                ret.username = user.UserName;
                ret.name = user.Name;


                newusers.Add(ret);




            } 
        return newusers;
        
        }

        public async Task<string> Register(RegisterDTO register)
        {
            ApplicationUser user = new ApplicationUser
            {
                Email = register.Email,
                UserName = register.Username,
                Name = register.Name,
                UserRole = register.Role,
                

                
                
            };

            var result = await _userManager.CreateAsync(user, register.Password);


         
                

            if (result.Succeeded)
                return user.Id;
            else throw new Exception($"Registration failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");








        }

        public async Task<AuthModel> RefreshTokenAsync(string token)
        {
            var autthModel = new AuthModel();

            var user =await  _userManager.Users.SingleOrDefaultAsync(u => u.refreshTokens!.Any(t => t.Token == token));

            if(user == null)
            {
                autthModel.IsAuthenticated = false;
                autthModel.Message = "invalid token";

                return autthModel;

            }


            var refreshToken = user.refreshTokens!.Single(t => t.Token == token);

            if(!refreshToken.IsActive)
            {
                autthModel.IsAuthenticated = false;
                autthModel.Message = "Invalid token";
                return autthModel;
            }


            refreshToken.RevokedOn = DateTime.UtcNow;

            var newRefreshToken = GenerateRefreshToken();

            user.refreshTokens.Add(newRefreshToken);

           await _userManager.UpdateAsync(user);


            autthModel.IsAuthenticated = true;
            autthModel.Email = user.Email;
            autthModel.Message = "Login Successfully";
            autthModel.role = user.UserRole;
            autthModel.RefreshTokenExpiration = newRefreshToken.ExpiresOn;
            autthModel.Token = await _tokenService.GenerateToken(user);
            autthModel.RefreshToken = newRefreshToken.Token;

            return autthModel;






        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var autthModel = new AuthModel();

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.refreshTokens!.Any(t => t.Token == token));

            if (user == null)
            {
               

                return false;

            }


            var refreshToken = user.refreshTokens!.Single(t => t.Token == token);

            if (!refreshToken.IsActive)
            {
                
                return false;
            }


            refreshToken.RevokedOn = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);
            return true;






        }

        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return; 

            var token = GeneratePasswordResetToken();
            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);

            await _userManager.UpdateAsync(user);

            var resetLink = $"http://localhost:5173/reset-password?token={Uri.EscapeDataString(token)}&email={email}";


            await _emailService.SendPasswordResetEmail(email, resetLink);
        }

        public async Task ResetPasswordAsync(ResetPasswordDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw new Exception("Invalid token or email");

            if (user.PasswordResetToken != dto.Token || user.PasswordResetTokenExpiry < DateTime.UtcNow)
                throw new Exception("Invalid or expired token");

            var resetResult = await _userManager.ResetPasswordAsync(
                user,
                await _userManager.GeneratePasswordResetTokenAsync(user),
                dto.NewPassword);

            if (!resetResult.Succeeded)
                throw new Exception(string.Join(", ", resetResult.Errors.Select(e => e.Description)));

            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;
            await _userManager.UpdateAsync(user);
        }

        private RefreshToken GenerateRefreshToken()
        {
            var randomNumber = new byte[32];

            using var generator = RandomNumberGenerator.Create();



            generator.GetBytes(randomNumber);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                CreatedOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddDays(10),


            };


        }

        private string GeneratePasswordResetToken()
        {
            var randomNumber = new byte[32];
            using var generator = RandomNumberGenerator.Create();
            generator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<string> RegisterAdminAsync(RegisterDTO dto, Guid createdBySsn)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("username, email and password are required");

            if (await _userManager.FindByNameAsync(dto.Username!) != null)
                throw new InvalidOperationException("Username already exists");

            if (await _userManager.FindByEmailAsync(dto.Email!) != null)
                throw new InvalidOperationException("Email already exists");

            var user = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Username,
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                UserRole = UserRole.Admin
            };

            var create = await _userManager.CreateAsync(user, dto.Password);
            if (!create.Succeeded)
                throw new InvalidOperationException(string.Join("; ", create.Errors.Select(e => e.Description)));

            return user.Id; // success: return id
        }

        public async Task UpdateUserAsync(Guid ssn, UpdateDTO dto, Guid changedBySsn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn || u.OrganizationSSN == ssn ||
                u.CenterSSN == ssn || u.CaregiverSSN == ssn || u.RelativeSSN == ssn);

            if (user == null) throw new KeyNotFoundException("User not found");

            // Update fields directly - NO RESTRICTIONS
            if (!string.IsNullOrWhiteSpace(dto.Name))
                user.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                user.Email = dto.Email;
                user.UserName = dto.Email;
                user.NormalizedEmail = dto.Email.ToUpperInvariant();
                user.NormalizedUserName = dto.Email.ToUpperInvariant();
            }

            if (!string.IsNullOrWhiteSpace(dto.Role) &&
                Enum.TryParse<UserRole>(dto.Role, true, out var parsedRole))
            {
                user.UserRole = parsedRole;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task AssignRoleAsync(Guid ssn, UserRole role, Guid changedBySsn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn || u.OrganizationSSN == ssn || u.CenterSSN == ssn || u.CaregiverSSN == ssn || u.RelativeSSN == ssn);

            if (user == null) throw new KeyNotFoundException("User not found");

            user.UserRole = role;
            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join("; ", res.Errors.Select(e => e.Description)));
        }

        // helper: pick any SSN field that exists on the user
        private Guid? GetAnySsn(ApplicationUser u)
        {
            if (u.PatientSSN != null) return u.PatientSSN;
            if (u.OrganizationSSN != null) return u.OrganizationSSN;
            if (u.CenterSSN != null) return u.CenterSSN;
            if (u.CaregiverSSN != null) return u.CaregiverSSN;
            if (u.RelativeSSN != null) return u.RelativeSSN;
            return null;
        }

        public async Task<IEnumerable<ReturnUsersDto>> ListUsersAsync(string? role = null, int page = 1, int pageSize = 50)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, true, out var parsedRole))
            {
                query = query.Where(u => u.UserRole == parsedRole);
            }

            // Execute the query and bring data into memory first
            var users = await query
                .Skip(Math.Max(0, page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Map to DTOs in-memory
            return users.Select(u => new ReturnUsersDto
            {
                ssn = GetAnySsn(u),
                username = u.UserName,
                name = u.Name,
                role = u.UserRole
            }).ToList(); // .ToList() ensures the task completes with a concrete list
        }

        public async Task<ReturnUsersDto?> GetUserBySsnAsync(Guid ssn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn ||
                u.OrganizationSSN == ssn ||
                u.CenterSSN == ssn ||
                u.CaregiverSSN == ssn ||
                u.RelativeSSN == ssn);

            if (user == null) return null;

            return new ReturnUsersDto
            {
                ssn = GetAnySsn(user),
                username = user.UserName,
                name = user.Name,
                role = user.UserRole
            };
        }

        public async Task ChangePasswordAsync(ClaimsPrincipal principal, ChangePasswordDTO dto)
        {
            var user = await _userManager.GetUserAsync(principal);
            if (user == null) throw new KeyNotFoundException("User not found");
            if (dto.NewPassword != dto.ConfirmPassword) throw new ArgumentException("Passwords do not match");

            var res = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join("; ", res.Errors.Select(e => e.Description)));
        }


        public async Task DeleteUserAsync(Guid ssn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn ||
                u.OrganizationSSN == ssn ||
                u.CenterSSN == ssn ||
                u.CaregiverSSN == ssn ||
                u.RelativeSSN == ssn);

            if (user == null)
                throw new KeyNotFoundException("User not found");

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to delete user: {errors}");
            }
        }

        public async Task<string> RegisterAdminAsync(RegisterDTO dto, Guid createdBySsn)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("username, email and password are required");

            if (await _userManager.FindByNameAsync(dto.Username!) != null)
                throw new InvalidOperationException("Username already exists");

            if (await _userManager.FindByEmailAsync(dto.Email!) != null)
                throw new InvalidOperationException("Email already exists");

            var user = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Username,
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                UserRole = UserRole.Admin
            };

            var create = await _userManager.CreateAsync(user, dto.Password);
            if (!create.Succeeded)
                throw new InvalidOperationException(string.Join("; ", create.Errors.Select(e => e.Description)));

            return user.Id; // success: return id
        }

        public async Task UpdateUserAsync(Guid ssn, UpdateDTO dto, Guid changedBySsn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn || u.OrganizationSSN == ssn ||
                u.CenterSSN == ssn || u.CaregiverSSN == ssn || u.RelativeSSN == ssn);

            if (user == null) throw new KeyNotFoundException("User not found");

            // Update fields directly - NO RESTRICTIONS
            if (!string.IsNullOrWhiteSpace(dto.Name))
                user.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                user.Email = dto.Email;
                user.UserName = dto.Email;
                user.NormalizedEmail = dto.Email.ToUpperInvariant();
                user.NormalizedUserName = dto.Email.ToUpperInvariant();
            }

            if (!string.IsNullOrWhiteSpace(dto.Role) &&
                Enum.TryParse<UserRole>(dto.Role, true, out var parsedRole))
            {
                user.UserRole = parsedRole;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task AssignRoleAsync(Guid ssn, UserRole role, Guid changedBySsn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn || u.OrganizationSSN == ssn || u.CenterSSN == ssn || u.CaregiverSSN == ssn || u.RelativeSSN == ssn);

            if (user == null) throw new KeyNotFoundException("User not found");

            user.UserRole = role;
            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join("; ", res.Errors.Select(e => e.Description)));
        }

        // helper: pick any SSN field that exists on the user
        private Guid? GetAnySsn(ApplicationUser u)
        {
            if (u.PatientSSN != null) return u.PatientSSN;
            if (u.OrganizationSSN != null) return u.OrganizationSSN;
            if (u.CenterSSN != null) return u.CenterSSN;
            if (u.CaregiverSSN != null) return u.CaregiverSSN;
            if (u.RelativeSSN != null) return u.RelativeSSN;
            return null;
        }

        public async Task<IEnumerable<ReturnUsersDto>> ListUsersAsync(string? role = null, int page = 1, int pageSize = 50)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, true, out var parsedRole))
            {
                query = query.Where(u => u.UserRole == parsedRole);
            }

            // Execute the query and bring data into memory first
            var users = await query
                .Skip(Math.Max(0, page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Map to DTOs in-memory
            return users.Select(u => new ReturnUsersDto
            {
                ssn = GetAnySsn(u),
                username = u.UserName,
                name = u.Name,
                role = u.UserRole
            }).ToList(); // .ToList() ensures the task completes with a concrete list
        }

        public async Task<ReturnUsersDto?> GetUserBySsnAsync(Guid ssn)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u =>
                u.PatientSSN == ssn ||
                u.OrganizationSSN == ssn ||
                u.CenterSSN == ssn ||
                u.CaregiverSSN == ssn ||
                u.RelativeSSN == ssn);

            if (user == null) return null;

            return new ReturnUsersDto
            {
                ssn = GetAnySsn(user),
                username = user.UserName,
                name = user.Name,
                role = user.UserRole
            };
        }

        public async Task ChangePasswordAsync(ClaimsPrincipal principal, ChangePasswordDTO dto)
        {
            var user = await _userManager.GetUserAsync(principal);
            if (user == null) throw new KeyNotFoundException("User not found");
            if (dto.NewPassword != dto.ConfirmPassword) throw new ArgumentException("Passwords do not match");

            var res = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!res.Succeeded) throw new InvalidOperationException(string.Join("; ", res.Errors.Select(e => e.Description)));
        }


    }
}
