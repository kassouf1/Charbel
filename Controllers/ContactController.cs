using FurniApp.Data;
using FurniApp.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace FurniApp.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required fields.";
                return View(model);
            }

            model.DateSent = DateTime.Now;

            _context.ContactMessages.Add(model);
            _context.SaveChanges();

            TempData["Success"] = "✅ Thank you for contacting us! We’ll get back to you soon.";
            return RedirectToAction("Index"); 
        }
    }
}
