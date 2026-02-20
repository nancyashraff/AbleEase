using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseDomain.Enums;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AbleEaseCore.IServices
{
    public interface IAccountService
    {
        Task<string> Register(RegisterDTO register);

        Task<AuthModel> Login(LoginDTO loginDto);

        Task<AuthModel> RefreshTokenAsync(string token);

        Task<bool> RevokeTokenAsync(string token);

        Task ForgotPasswordAsync(string email);
        Task ResetPasswordAsync(ResetPasswordDTO dto);

        Task<IEnumerable<ReturnUsersDto>> GetAllUsernames();



        Task<IEnumerable<ReturnUsersDto>> ListUsersAsync(string? role = null, int page = 1, int pageSize = 50);
        Task<ReturnUsersDto?> GetUserBySsnAsync(Guid ssn);
        Task<String> RegisterAdminAsync(RegisterDTO dto, Guid createdBySsn);
        Task UpdateUserAsync(Guid ssn, UpdateDTO dto, Guid changedBySsn);
        Task AssignRoleAsync(Guid ssn, UserRole role, Guid changedBySsn);

        Task ChangePasswordAsync(ClaimsPrincipal principal, ChangePasswordDTO dto);

        Task DeleteUserAsync(Guid ssn);

    }
}
