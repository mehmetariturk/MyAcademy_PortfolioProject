using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_PortfolioProject.Areas.Admin.Models.ViewModels;
using MyAcademy_PortfolioProject.Context;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly PortfolioContext _context;

        public DashboardController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                ProjectCount = _context.Projects.Count(),
                ActiveProjectCount = _context.Projects.Count(x => x.IsActive),
                MessageCount = _context.Messages.Count(),
                UnreadMessageCount = _context.Messages.Count(x => !x.IsRead),
                ExperienceCount = _context.Experiences.Count(),
                TechnologyCount = _context.TechnicalSkills.Count(),
                LatestMessages = _context.Messages.OrderByDescending(x => x.SendDate).Take(5).ToList(),
                Categories = _context.Categories.Include(x => x.Projects).ToList(),
            };
            return View(model);
        }
    }
}
