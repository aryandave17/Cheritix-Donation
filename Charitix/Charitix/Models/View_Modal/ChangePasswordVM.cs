using System.ComponentModel.DataAnnotations;

namespace Charitix.Models.View_Modal
{
    public class ChangePasswordVM
    {
        [Required(ErrorMessage = "Email is requird.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "NewPassword is requird.")]
        [StringLength(40, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = " New Password")]
        [Compare("ConfirmNewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string NewPassword { get; set; }


        [Required(ErrorMessage = "Confirm Password is requird.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]

        public string ConfirmNewPassword { get; set; }
    }

}
