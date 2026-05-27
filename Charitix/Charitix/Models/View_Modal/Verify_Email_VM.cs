using System.ComponentModel.DataAnnotations;

namespace Charitix.Models.View_Modal
{
    public class Verify_Email_VM
    {
        [Required(ErrorMessage = "Email is requird.")]
        [EmailAddress]
        public string Email { get; set; }
    }

}

