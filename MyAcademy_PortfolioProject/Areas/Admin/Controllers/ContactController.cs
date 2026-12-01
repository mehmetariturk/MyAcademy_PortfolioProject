using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactController : Controller
    {
        private readonly PortfolioContext _context;

        public ContactController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("ContactList");
        }

        public IActionResult ContactList()
        {
            var values = _context.Contacts.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateContact()
        {
            if (_context.Contacts.Any())
            {
                return RedirectToAction("ContactList");
            }
            return View();
        }

        [HttpPost]
        public IActionResult CreateContact(Contact contact)
        {
            if (_context.Contacts.Any())
            {
                return RedirectToAction("ContactList");
            }
            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            _context.Contacts.Add(contact);
            _context.SaveChanges();
            TempData["Success"] = "Contact created successfully.";
            return RedirectToAction("ContactList");
        }

        [HttpGet]
        public IActionResult UpdateContact(int id)
        {
            var value = _context.Contacts.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateContact(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return View(contact);
            }
            _context.Contacts.Update(contact);
            _context.SaveChanges();
            TempData["Success"] = "Contact updated successfully.";
            return RedirectToAction("ContactList");
        }
    }
}
