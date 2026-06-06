using Microsoft.AspNetCore.Mvc;
using SmartDecisionAPI.Services;
using System.Threading.Tasks;

namespace SmartDecisionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AuthService _authService;

        public UsersController(AuthService authService)
        {
            _authService = authService;
        }

        // 1. البحث عن مستخدم بواسطة البريد الإلكتروني
        [HttpGet("find")]
        public async Task<IActionResult> FindUser(string email)
        {
            if (string.IsNullOrEmpty(email)) return BadRequest("Email is required");

            var user = await _authService.FindUserByEmail(email);

            if (user == null) return NotFound("User not found in the client database");

            return Ok(user);
        }

        // 2. تعيين أو تحديث دور المستخدم (Assign/Update Role)
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] UserRoleAssignment model)
        {
            if (model == null || model.UserId <= 0) return BadRequest("Invalid data");

            var success = await _authService.AssignRoleToUser(model.UserId, model.RoleId);

            if (success) return Ok(new { message = "Permissions updated successfully" });

            return StatusCode(500, "Error updating permissions");
        }

        // 3. سحب كافة الصلاحيات (Revoke Access)
        [HttpDelete("revoke-access/{userId}")]
        public async Task<IActionResult> RevokeAccess(int userId)
        {
            var success = await _authService.RevokeUserAccess(userId);

            if (success) return Ok(new { message = "All permissions revoked successfully" });

            return StatusCode(500, "Error revoking permissions");
        }
    }

    // Model لغرض استقبال البيانات من React
    public class UserRoleAssignment
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}