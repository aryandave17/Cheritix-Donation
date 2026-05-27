using Microsoft.AspNetCore.Identity;

namespace Charitix.Models
{
    public class Users  : IdentityUser
    {
        public string FullName { get; set; }
    }

}
