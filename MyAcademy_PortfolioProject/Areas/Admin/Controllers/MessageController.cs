using Microsoft.AspNetCore.Mvc;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;

        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("MessageList");
        }

        public IActionResult MessageList(string? search, string? sort)
        {
            var values = _context.Messages.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                values = values.Where(x => x.NameSurname.Contains(search)
                                        || x.Email.Contains(search)
                                        || x.Subject.Contains(search));
            }

            // Sorting
            if (sort == "oldest")
                values = values.OrderBy(x => x.SendDate);
            else if (sort == "unread")
                values = values.OrderBy(x => x.IsRead).ThenByDescending(x => x.SendDate);
            else
                values = values.OrderByDescending(x => x.SendDate);

            ViewBag.Search = search;
            ViewBag.Sort = sort;
            return View(values.ToList());
        }

        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value == null)
            {
                return RedirectToAction("MessageList");
            }
            _context.Messages.Remove(value);
            _context.SaveChanges();
            TempData["Success"] = "Message deleted successfully";
            return RedirectToAction("MessageList");
        }

        public IActionResult ChangeReadStatus(int id)
        {
            var value = _context.Messages.Find(id);
            if (value == null)
            {
                return RedirectToAction("MessageList");
            }
            value.IsRead = !value.IsRead;
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }


    }
}
