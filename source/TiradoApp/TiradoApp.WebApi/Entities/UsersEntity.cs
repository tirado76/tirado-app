using System.ComponentModel.DataAnnotations;
using System.Data;

namespace TiradoApp.WebApi.Entities
{
    public class UsersEntity
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public Guid RoleId { get; set; }
        public RolesEntity Role { get; set; } = null!;

        public bool IsTwoFactorEnabled { get; set; } = true;
        public string? TwoFactorCode { get; set; }
        public DateTime? TwoFactorExpiry { get; set; }
    }

    public record LoginDto([Required, EmailAddress] string Email, [Required] string Password);
    public record Verify2FaDto([Required, EmailAddress] string Email, [Required] string Code);
}
