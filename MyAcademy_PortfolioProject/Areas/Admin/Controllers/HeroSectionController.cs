using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HeroSectionController : Controller
    {
        private readonly PortfolioContext _context;

        public HeroSectionController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("HeroSectionList");
        }

        public IActionResult HeroSectionList()
        {
            var values = _context.HeroSections.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateHeroSection()
        {
            if (_context.HeroSections.Any())
            {
                return RedirectToAction("HeroSectionList");
            }
            return View();
        }

        [HttpPost]
        public IActionResult CreateHeroSection(HeroSection heroSection)
        {
            if (_context.HeroSections.Any())
            {
                return RedirectToAction("HeroSectionList");
            }
            if (!ModelState.IsValid)
            {
                return View(heroSection);
            }
            _context.HeroSections.Add(heroSection);
            _context.SaveChanges();
            TempData["Success"] = "HeroSection added successfully";
            return RedirectToAction("HeroSectionList");
        }

        public IActionResult DeleteHeroSection(int id)
        {
            var value = _context.HeroSections.Find(id);
            if (value == null)
            {
                return RedirectToAction("HeroSectionList");
            }
            _context.HeroSections.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "HeroSection deleted successfully";
            return RedirectToAction("HeroSectionList");
        }

        [HttpGet]
        public IActionResult UpdateHeroSection(int id)
        {
            var values = _context.HeroSections.Find(id);
            return View(values);
        }

        [HttpPost]
        public IActionResult UpdateHeroSection(HeroSection heroSection)
        {
            if (!ModelState.IsValid)
            {
                return View(heroSection);
            }
            _context.HeroSections.Update(heroSection);
            _context.SaveChanges();
            TempData["Success"] = "HeroSection updated successfully";
            return RedirectToAction("HeroSectionList");
        }
    }
}
