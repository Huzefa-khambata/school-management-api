
using HSMS.API.BO;
using HSMS.API.Middleware;
using HSMS.API.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HSMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthRepository _authRepository;
        private readonly IConfiguration _configuration;
        private readonly SchoolSettingRepository _settingRepository;

        public AuthController(
            AuthRepository authRepository,
            IConfiguration configuration,
            SchoolSettingRepository settingRepository)
        {
            _authRepository = authRepository;
            _configuration = configuration;
            _settingRepository = settingRepository;
        }

        // VALIDATE USER LOGIN
        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginRequestBO UserData)
        {
            var user = _authRepository.GetUserForLogin(UserData.UserId);

            if (user == null ||
                string.IsNullOrWhiteSpace(user.PasswordHash) ||
                !BCrypt.Net.BCrypt.Verify(UserData.Password, user.PasswordHash))
            {
                return BadRequest(new { message = "Invalid Username or Password" });
            }

            if (user.IsActive != 1 || user.Status != "Active")
            {
                return BadRequest(new { message = "User account is inactive" });
            }

            string? closed = SchoolRulesMiddleware.ClosedMessage(user.RoleName, _settingRepository);
            if (closed != null)
            {
                return BadRequest(new { message = closed });
            }

            var LoginID = user.EmployeeId;


            var jwtKey = _configuration["Jwt:Key"];

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, LoginID.ToString()),
                new Claim(ClaimTypes.Role, user.RoleName ?? "")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            _authRepository.UpdateLastLogin(user.UserId);

            return new JsonResult(new
            {
                user = new
                {
                    token = tokenString,
                    userId = user.UserId,
                    employeeId = user.EmployeeId,
                    roleId = user.RoleId,
                    roleName = user.RoleName
                }
            });
        }

        // TEMPORARY: GENERATE BCRYPT PASSWORD HASH
        [HttpGet("GeneratePasswordHash")]
        public IActionResult GeneratePasswordHash()
        {
            return Ok(BCrypt.Net.BCrypt.HashPassword("1"));
        }
    }
}
