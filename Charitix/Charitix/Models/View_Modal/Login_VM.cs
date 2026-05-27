using System.ComponentModel.DataAnnotations;

namespace Charitix.Models.View_Modal
{
    public class Login_VM
    {
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid Email Address. Use format abc@xyz.com")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is requird.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
