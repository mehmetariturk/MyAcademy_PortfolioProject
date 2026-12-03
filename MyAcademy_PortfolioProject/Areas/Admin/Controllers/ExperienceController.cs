using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExperienceController : Controller
    {
        private readonly PortfolioContext _context;

        public ExperienceController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("ExperienceList");
        }

        public IActionResult ExperienceList()
        {
            var values = _context.Experiences.Include(x => x.TechnicalSkills).OrderByDescending(x => x.StartDate).ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateExperience()
        {
            ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult CreateExperience(Experience experience, List<int> selectedTechIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
                return View(experience);
            }
            
            experience.TechnicalSkills = _context.TechnicalSkills.Where(x => selectedTechIds.Contains(x.TechnicalSkillId)).ToList();
            _context.Experiences.Add(experience);
            _context.SaveChanges();
            TempData["Success"] = "Experience added successfully";
            return RedirectToAction("ExperienceList");
        }

        public IActionResult DeleteExperience(int id)
        {
            var value = _context.Experiences.Find(id);
            if (value == null)
            {
                return RedirectToAction("ExperienceList");
            }
            _context.Experiences.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Experience deleted successfully";
            return RedirectToAction("ExperienceList");
        }

        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
            var value = _context.Experiences.Include(x => x.TechnicalSkills).FirstOrDefault(x => x.ExperienceId == id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateExperience(Experience experience, List<int> selectedTechIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TechnicalSkills = _context.TechnicalSkills.ToList();
                return View(experience);
            }

            var value = _context.Experiences.Include(x => x.TechnicalSkills).FirstOrDefault(x => x.ExperienceId == experience.ExperienceId);

            value.Title = experience.Title;
            value.CompanyName = experience.CompanyName;
            value.SideTitle = experience.SideTitle;
            value.WorkType = experience.WorkType;
            value.StartDate = experience.StartDate;
            value.EndDate = experience.EndDate;
            value.IconUrl = experience.IconUrl;
            value.IsActive = experience.IsActive;
            value.Description = experience.Description;

            value.TechnicalSkills.Clear();
            value.TechnicalSkills.AddRange(_context.TechnicalSkills.Where(x => selectedTechIds.Contains(x.TechnicalSkillId)).ToList());

            _context.SaveChanges();
            TempData["Success"] = "Experience updated successfully";
            return RedirectToAction("ExperienceList");

        }
    }
}
