using System.ComponentModel.DataAnnotations;

namespace Charitix.Models.View_Modal
{
    public class Register_VM
    {
        [Required(ErrorMessage = "Name is requird.")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid Email Address. Use format abc@xyz.com")]
        [EmailAddress]
        public string Email { get; set; }


        [Required(ErrorMessage = "Password is requird.")]
        [StringLength(40, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage = "The password and confirmation password do not match.")]
        public string Password { get; set; }


        [Required(ErrorMessage = "ConfirmPassword is requird.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }


}
