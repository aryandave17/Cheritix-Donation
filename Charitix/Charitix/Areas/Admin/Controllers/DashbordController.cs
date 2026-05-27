using Charitix.Data;
using Data_Modal.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Charitix.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashbordController : Controller
    {
        public readonly AppDbContext _Db;

        public DashbordController(AppDbContext Db)
        {
            _Db = Db;
        }

        //Front Admin Dashboad Show Page

        public IActionResult Details()
        {
            // Total campaigns
            var totalCampaigns = _Db.tAdmin.Count();

            // Total raised across all campaigns
            var totalRaised = _Db.tAdmin.Sum(c => c.RaisedAmount);

            // Active donors (distinct emails)
            var activeDonors = _Db.tDonation.Select(d => d.Email).Distinct().Count();

            // Donor list for modal/details
            var donorList = _Db.tDonation
                .GroupBy(d => d.Email)
                .Select(g => new
                {
                    Name = g.FirstOrDefault().FirstName + " " + g.FirstOrDefault().LastName,
                    Email = g.Key,
                    TotalDonated = g.Sum(x => x.Amount)
                })
                .ToList();

            // Recent activities (latest donations & campaigns)
            var recentDonations = _Db.tDonation
                .OrderByDescending(d => d.DonationDate)
                .Take(5)
                .ToList();

            var recentCampaigns = _Db.tAdmin
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToList();

            // Chart data
            var chartLabels = _Db.tAdmin.Select(c => c.Heading).ToList();
            var chartValues = _Db.tAdmin.Select(c => c.RaisedAmount).ToList();

            // Prepare the model with donors list
            var model = new
            {
                TotalCampaigns = totalCampaigns,
                TotalRaised = totalRaised,
                ActiveDonors = activeDonors,
                DonorList = donorList,          // ✅ added donor list
                RecentDonations = recentDonations,
                RecentCampaigns = recentCampaigns,
                ChartLabels = chartLabels,
                ChartValues = chartValues
            };

            return View(model);
        }


        public IActionResult Index()
        {
            List<Adminer> admins = _Db.tAdmin.ToList();
            return View(admins);
        }

        // GET: Admin/Create
        public IActionResult Create()
        {
            Adminer adminer = new Adminer();
            return View(adminer);
        }

        [HttpPost]
        public IActionResult SaveCreate(Adminer adminer, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    ImageFile.CopyTo(ms);
                    adminer.ImageData = ms.ToArray();
                }

                _Db.tAdmin.Add(adminer);
                _Db.SaveChanges();

                TempData["success"] = "Card created successfully!";
                return RedirectToAction("Index", "Dashbord", new { area = "Admin" });
            }

            TempData["error"] = "Failed to create card. Please try again.";
            return View("Create", adminer);
        }

        // GET: Admin/Edit/5
        public IActionResult Edit(int id)
        {
            var adminer = _Db.tAdmin.FirstOrDefault(x => x.Id == id);
            if (adminer == null)
            {
                return NotFound();
            }
            return View(adminer);
        }

        [HttpPost]
        public IActionResult Edit(Adminer adminer, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                var existing = _Db.tAdmin.FirstOrDefault(x => x.Id == adminer.Id);
                if (existing == null) return NotFound();

                _Db.Entry(existing).CurrentValues.SetValues(adminer);

                if (ImageFile != null && ImageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    ImageFile.CopyTo(ms);
                    existing.ImageData = ms.ToArray();
                }

                _Db.SaveChanges();

                TempData["success"] = "Card updated successfully!";
                return RedirectToAction("Index", "Dashbord", new { area = "Admin" });
            }

            TempData["error"] = "Failed to update card.";
            return View(adminer);
        }

        public IActionResult Delete(int id)
        {
            var adminer = _Db.tAdmin.FirstOrDefault(x => x.Id == id);
            if (adminer == null)
                return NotFound();

            return View(adminer);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var adminer = _Db.tAdmin.FirstOrDefault(x => x.Id == id);
            if (adminer == null)
                return NotFound();

            _Db.tAdmin.Remove(adminer);
            _Db.SaveChanges();

            TempData["success"] = "Card deleted successfully!";
            return RedirectToAction("Index", "Dashbord", new { area = "Admin" });
        }
    }
}
