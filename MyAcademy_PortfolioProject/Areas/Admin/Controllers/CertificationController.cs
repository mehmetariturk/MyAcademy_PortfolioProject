using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CertificationController : Controller
    {
        private readonly PortfolioContext _context;

        public CertificationController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("CertificationList");
        }

        public IActionResult CertificationList()
        {
            var value = _context.Certifications.OrderByDescending(x => x.DateTime).ToList();
            return View(value);
        }

        [HttpGet]
        public IActionResult CreateCertification()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCertification(Certification certification)
        {
            if (!ModelState.IsValid)
            {
                return View(certification);
            }
            _context.Certifications.Add(certification);
            _context.SaveChanges();
            TempData["Success"] = "Certification created successfully.";
            return RedirectToAction("CertificationList");
        }

        public IActionResult DeleteCertification(int id)
        {
            var value = _context.Certifications.Find(id);
            if (value == null)
            {
                return RedirectToAction("CertificationList");
            }
            _context.Certifications.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Certification deleted successfully.";
            return RedirectToAction("CertificationList");
        }

        [HttpGet]
        public IActionResult UpdateCertification(int id)
        {
            var value = _context.Certifications.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateCertification(Certification certification)
        {
            if (!ModelState.IsValid)
            {
                return View(certification);
            }
            _context.Certifications.Update(certification);
            _context.SaveChanges();
            TempData["Success"] = "Certification updated successfully.";
            return RedirectToAction("CertificationList");
        }
    }
}
