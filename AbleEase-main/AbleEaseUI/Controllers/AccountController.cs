using AbleEaseCore.DTOs.AccountDTOs;
using AbleEaseCore.DTOs.PatientDTOs;
using AbleEaseCore.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace AbleEaseUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAccountService accountService, ILogger<AccountController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO register)
        {
            var message = await _accountService.Register(register);
            return Ok(message);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO login)
        {
            var message = await _accountService.Login(login);
            if (message.IsAuthenticated)
            {
                SetRefreshTokenInCookie(message.RefreshToken!, message.RefreshTokenExpiration);
                return Ok(message);
            }
            return BadRequest(message.Message);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var token = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(token)) return BadRequest("No refresh token found");

            var result = await _accountService.RevokeTokenAsync(token);
            Response.Cookies.Delete("refreshToken");

            if (!result) return BadRequest("Invalid token or already revoked");
            return Ok("Logged out successfully");
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken == null) return BadRequest("Token not found");

            var model = await _accountService.RefreshTokenAsync(refreshToken);
            if (!model.IsAuthenticated) return BadRequest(model.Message);

            SetRefreshTokenInCookie(model.RefreshToken!, model.RefreshTokenExpiration);
            return Ok(model);
        }

        [HttpPost("revoke-token")]
        public async Task<IActionResult> RevokeToken()
        {
            var token = Request.Cookies["refreshToken"];
            if (token == null) return BadRequest("token is required");

            var result = await _accountService.RevokeTokenAsync(token);
            if (!result) return BadRequest("Invalid Token");

            Response.Cookies.Delete("refreshToken");
            return Ok();
        }

        [HttpGet("GetUsernames")]
        public async Task<ActionResult<IEnumerable<PatientUsername>>> GetAllPatientsUsernames()
        {
            var patients = await _accountService.GetAllUsernames();
            return Ok(patients);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            await _accountService.ForgotPasswordAsync(email);
            return Ok("If the email exists, reset instructions were sent");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            try
            {
                await _accountService.ResetPasswordAsync(dto);
                return Ok("Password reset successfully");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ResetPassword failed");
                return BadRequest(ex.Message);
            }
        }

        // --- ADMIN endpoints ---

        [HttpGet("Users")]
        public async Task<IActionResult> GetUsers([FromQuery] string? role = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            var result = await _accountService.ListUsersAsync(role, page, pageSize);
            return Ok(result);
        }

        [HttpGet("User/{ssn}")]
        public async Task<IActionResult> GetUser(Guid ssn)
        {
            var user = await _accountService.GetUserBySsnAsync(ssn);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost("RegisterAdmin")]
        public async Task<IActionResult> RegisterAdmin(RegisterDTO dto)
        {
            try
            {
                var adminSsnClaim = User.FindFirst("ssn")?.Value;
                if (string.IsNullOrEmpty(adminSsnClaim)) return Forbid();
                var adminSsn = Guid.Parse(adminSsnClaim);

                var newId = await _accountService.RegisterAdminAsync(dto, adminSsn);
                return Ok(new { id = newId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RegisterAdmin failed");
                return StatusCode(500, "Server error");
            }
        }

        [HttpPut("Update/{ssn:guid}")]
        public async Task<IActionResult> UpdateUser(Guid ssn, [FromBody] UpdateDTO dto)
        {
            try
            {
                var adminSsnClaim = User.FindFirst("ssn")?.Value;
                var adminSsn = string.IsNullOrEmpty(adminSsnClaim)
                    ? Guid.Empty
                    : Guid.Parse(adminSsnClaim);

                await _accountService.UpdateUserAsync(ssn, dto, adminSsn);

                return Ok(new { message = "User updated successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "User not found: {SSN}", ssn);
                return NotFound(new { message = "User not found" });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation during user update");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateUser failed for SSN: {SSN}", ssn);
                return StatusCode(500, new { message = "An error occurred while updating user" });
            }
        }

        [HttpPost("AssignRole/{ssn}")]
        public async Task<IActionResult> AssignRole(Guid ssn, AssignRoleDto dto)
        {
            try
            {
                var adminSsnClaim = User.FindFirst("ssn")?.Value;
                if (string.IsNullOrEmpty(adminSsnClaim)) return Forbid();
                var adminSsn = Guid.Parse(adminSsnClaim);

                await _accountService.AssignRoleAsync(ssn, dto.Role, adminSsn);
                return Ok("Role updated");
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AssignRole failed");
                return StatusCode(500, "Server error");
            }
        }

        private void SetRefreshTokenInCookie(string refreshToken, DateTime Expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = Expires.ToLocalTime(),
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO dto)
        {
            try
            {
                await _accountService.ChangePasswordAsync(User, dto);
                return Ok("Password changed");
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException) { return NotFound("User not found"); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{ssn}")]
        public async Task<IActionResult> DeleteUser(Guid ssn)
        {
            try
            {
                await _accountService.DeleteUserAsync(ssn);
                return Ok(new { message = "User deleted successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteUser failed for SSN: {ssn}", ssn);
                return StatusCode(500, "Internal server error during deletion");
            }
        }

    }
}