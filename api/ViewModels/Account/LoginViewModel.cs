using System.ComponentModel.DataAnnotations;

namespace api.ViewModels.Account
{
    public class LoginViewModel
{
[Required]
[MaxLength(30, ErrorMessage = "Max 30 tecken.")]
public required string UserName { get; set; }
public required string Password { get; set; }
}
}