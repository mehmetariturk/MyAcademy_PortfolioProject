using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillController : Controller
    {
        private readonly PortfolioContext _context;

        public SkillController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("SkillList");
        }

        public IActionResult SkillList()
        {
            var values = _context.Skills.Include(x => x.TechnicalSkills).ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSkill()
        {
            ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult CreateSkill(Skill skill, List<int> selectedTechIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
                return View(skill);
            }

            skill.TechnicalSkills = _context.TechnicalSkills.Where(x => selectedTechIds.Contains(x.TechnicalSkillId)).ToList();

            _context.Skills.Add(skill);
            _context.SaveChanges();
            TempData["Success"] = "Skill added successfully";
            return RedirectToAction("SkillList");
        }

        public IActionResult DeleteSkill(int id)
        {
            var value = _context.Skills.Find(id);
            if (value == null)
            {
                return RedirectToAction("SkillList");
            }
            _context.Skills.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Skill deleted successfully";
            return RedirectToAction("SkillList");
        }

        [HttpGet]
        public IActionResult UpdateSkill(int id)
        {
            ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
            var value = _context.Skills.Include(x => x.TechnicalSkills).FirstOrDefault(x => x.SkillId == id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateSkill(Skill skill, List<int> selectedTechIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
                return View(skill);
            }

            var value = _context.Skills.Include(x => x.TechnicalSkills).FirstOrDefault(x => x.SkillId == skill.SkillId);

            value.SkillTitle = skill.SkillTitle;
            value.SkillDescription = skill.SkillDescription;
            value.IconUrl = skill.IconUrl;
            value.IsActive = skill.IsActive;

            value.TechnicalSkills.Clear();
            value.TechnicalSkills.AddRange(_context.TechnicalSkills.Where(x => selectedTechIds.Contains(x.TechnicalSkillId)).ToList());

            _context.SaveChanges();
            TempData["Success"] = "Skill updated successfully";
            return RedirectToAction("SkillList");
        }
    }
}
