
namespace HSMS.API.BO
{
    public class AuthUserBO
    {
        public string UserId { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;


        public int? RoleId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;

        public string? RoleName { get; set; }

        public string? Status { get; set; }

        public int? IsActive { get; set; }
    }
}
