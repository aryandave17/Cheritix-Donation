using Charitix.Data;
using Charitix.Models;
using Data_Modal.Contact;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Charitix.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _DB;

        public HomeController(AppDbContext dB)
        {
            _DB = dB;
        }

        public IActionResult Index()
        {
            var donations = _DB.tAdmin.ToList(); 
            return View(donations); 
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            ContactForms contactForms = new ContactForms();
            return View(contactForms);
        }

        [HttpPost]
        public IActionResult SaveContact(ContactForms model)
        {
            if (ModelState.IsValid)
            {
                _DB.tContact.Add(model);
                _DB.SaveChanges();
                TempData["Success"] = "Your message has been sent successfully!";
                return RedirectToAction("Index");
            }
            return View(model);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
