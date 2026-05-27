using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Modal.Admin
{
    public class Adminer
    {
       
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Category { get; set; }  

            [Required]
            [StringLength(100)]
            public string Heading { get; set; }  

            [Required]
            public string Description { get; set; }  

            public byte[]? ImageData { get; set; }  

            [Required]
            public int TargetAmount { get; set; }  

            public int RaisedAmount { get; set; } = 0; 

            public DateTime CreatedAt { get; set; } = DateTime.Now; 
        }
}


