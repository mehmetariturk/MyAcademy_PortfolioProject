using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TechnicalSkillController : Controller
    {
        private readonly PortfolioContext _context;

        public TechnicalSkillController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("TechnicalSkillList");
        }

        public IActionResult TechnicalSkillList()
        {
            var values = _context.TechnicalSkills.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateTechnicalSkill()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateTechnicalSkill(TechnicalSkill technicalSkill)
        {
            if (!ModelState.IsValid)
            {
                return View(technicalSkill);
            }

            _context.TechnicalSkills.Add(technicalSkill);
            _context.SaveChanges();
            TempData["Success"] = "Technical Skill added successfully";
            return RedirectToAction("TechnicalSkillList");
        }

        public IActionResult DeleteTechnicalSkill(int id)
        {
            var value = _context.TechnicalSkills.Find(id);
            if (value == null)
            {
                return RedirectToAction("TechnicalSkillList");
            }
            _context.TechnicalSkills.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Technical Skill deleted successfully";
            return RedirectToAction("TechnicalSkillList");
        }

        [HttpGet]
        public IActionResult UpdateTechnicalSkill(int id)
        {
            var value = _context.TechnicalSkills.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateTechnicalSkill(TechnicalSkill technicalSkill)
        {
            if (!ModelState.IsValid)
            {
                return View(technicalSkill);
            }

            _context.TechnicalSkills.Update(technicalSkill);
            _context.SaveChanges();
            TempData["Success"] = "Technical Skill updated successfully";
            return RedirectToAction("TechnicalSkillList");
        }
    }
}
