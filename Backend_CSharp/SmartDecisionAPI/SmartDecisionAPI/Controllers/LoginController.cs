using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SmartDecisionAPI.Services;
using SmartDecisionAPI.Models;


namespace SmartDecisionAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IConfiguration _config;

        public LoginController(AuthService authService, IConfiguration config)
        {
            _authService = authService;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _authService.GetUserWithPermissions(model.Username);

            // أمان: رسالة خطأ موحدة لعدم إعطاء تلميحات للمخترق
            if (user == null || !_authService.VerifyPassword(model.Password, user.PasswordHash))
                return Unauthorized(new { message = "خطأ في اسم المستخدم أو كلمة المرور" });

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("UserID", user.UserID.ToString())
        };

            foreach (var permission in user.Permissions)
            {
                claims.Add(new Claim("permission", permission));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:DurationInMinutes"])),
                signingCredentials: creds
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            // --- الخطوة الأمنية الكبرى: ضبط الكوكيز ---
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,        // منع JavaScript من قراءته (حماية من XSS)
                Secure = true,          // إجبار النقل عبر HTTPS فقط
                SameSite = SameSiteMode.Strict, // حماية من هجمات CSRF
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:DurationInMinutes"]))
            };

            Response.Cookies.Append("AuthToken", token, cookieOptions);

            // نرجع فقط المعلومات غير الحساسة
            return Ok(new
            {
                username = user.Username,
                permissions = user.Permissions
            });
        }
    }
    public class LoginModel { public string Username { get; set; } public string Password { get; set; } }
}
