using Charitix.Data;
using Data_Modal.Donation_Field;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Charitix.Controllers
{
    [Authorize]
    public class DonationController : Controller
    {
        private readonly AppDbContext _context;

        public DonationController(AppDbContext context)
        {
            _context = context;
        }


        // GET: Donation/Create
        public IActionResult Create(string category)
        {
            ViewBag.Category = category; // card ka naam pass karenge
            return View();
        }

        // POST: Donation/Create
        [HttpPost]
        public IActionResult Create(Donation donation)
        {
            if (ModelState.IsValid)
            {
                _context.tDonation.Add(donation);
                _context.SaveChanges();

                return RedirectToAction("Summary", new { email = donation.Email });
            }
            return View(donation);
        }

        // Summary page (total donations by this user)
        public IActionResult Summary(string email)
        {
            var donations = _context.tDonation
                                    .Where(d => d.Email == email)
                                    .ToList();

            ViewBag.Total = donations.Sum(d => d.Amount);
            return View(donations);
        }
    }
}
