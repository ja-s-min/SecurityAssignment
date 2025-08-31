using System.ComponentModel.DataAnnotations;

namespace api.ViewModels.Account
{
    public class RolePostViewModel
    {
    [Required]
    [MaxLength(30, ErrorMessage = "Max 30 tecken.")]
        public required string RoleName { get; set; }
    }
}