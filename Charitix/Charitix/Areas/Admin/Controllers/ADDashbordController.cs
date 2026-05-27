using Charitix.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Charitix.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ADDashbordController : Controller
    {

        private readonly AppDbContext _Db;
         public ADDashbordController(AppDbContext db)
        {
            _Db = db;
        }

        // GET: Admin/Donation
        public IActionResult Index()
        {
            var donations = _Db.tDonation
                               .OrderByDescending(d => d.DonationDate)
                               .ToList();

            return View(donations);
        }


    }
}
