using Charitix.Models;
using Data_Modal.Admin;
using Data_Modal.Contact;
using Data_Modal.Donation_Field;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Charitix.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public AppDbContext(DbContextOptions <AppDbContext> options) : base(options)
        {
        }


        public DbSet<Donation> tDonation { get; set; }

        public DbSet<Adminer> tAdmin { get; set; }

        public DbSet<ContactForms> tContact { get; set; }
    }

}
