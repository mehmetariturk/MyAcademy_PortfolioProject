using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class WorkflowController : Controller
    {
        private readonly PortfolioContext _context;

        public WorkflowController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("WorkflowList");
        }

        public IActionResult WorkflowList()
        {
            var value = _context.Workflows.OrderBy(x => x.StepOrder).ToList();
            return View(value);
        }

        [HttpGet]
        public IActionResult CreateWorkflow()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateWorkflow(Workflow workflow)
        {
            if (!ModelState.IsValid)
            {
                return View(workflow);
            }
            _context.Workflows.Add(workflow);
            _context.SaveChanges();
            TempData["Success"] = "Workflow created successfully.";
            return RedirectToAction("WorkflowList");
        }

        public IActionResult DeleteWorkflow(int id)
        {
            var value = _context.Workflows.Find(id);
            if (value == null)
            {
                return RedirectToAction("WorkflowList");
            }
            _context.Workflows.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Workflow deleted successfully.";
            return RedirectToAction("WorkflowList");
        }

        [HttpGet]
        public IActionResult UpdateWorkflow(int id)
        {
            var value = _context.Workflows.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateWorkflow(Workflow workflow)
        {
            if (!ModelState.IsValid)
            {
                return View(workflow);
            }
            _context.Workflows.Update(workflow);
            _context.SaveChanges();
            TempData["Success"] = "Workflow updated successfully.";
            return RedirectToAction("WorkflowList");
        }
    }
}
