using System.ComponentModel.DataAnnotations;

namespace api.ViewModels.Account
{
    public class ChangePasswordViewModel
    {
        public required string UserName { get; set; }
        public required string CurrentPassword { get; set; }
        public required string NewPassword { get; set; }
    }
}