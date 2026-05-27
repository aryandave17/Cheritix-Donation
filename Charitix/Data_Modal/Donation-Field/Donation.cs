using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Modal.Donation_Field
{
    public class Donation
    {
            [Key]
            public int Id { get; set; }

            [Required(ErrorMessage = "First Name is required")]
            [StringLength(100, ErrorMessage = "First Name cannot exceed 100 characters")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "Last Name is required")]
            [StringLength(100, ErrorMessage = "Last Name cannot exceed 100 characters")]
            public string LastName { get; set; }

            [Required(ErrorMessage = "Email is required")]
            [RegularExpression(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid Email Address. Use format abc@xyz.com")]
             public string Email { get; set; }


            [Required(ErrorMessage = "Amount is required")]
            [Range(1, int.MaxValue, ErrorMessage = "Amount must be greater than 0")]
            public int Amount { get; set; }

            // Kis card pe donate kiya (Food, Water, Money)
            [Required(ErrorMessage = "Category is required")]
            [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
            public string Category { get; set; }

            public DateTime DonationDate { get; set; } = DateTime.Now;
        }
}


