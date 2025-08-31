using System.ComponentModel.DataAnnotations;

namespace api.ViewModels.Account
{
    public class RegisterUserViewModel : LoginViewModel
    {
    [Required]
    [MaxLength(30, ErrorMessage = "Max 30 tecken.")]
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
    }

}