using Microsoft.AspNetCore.Mvc;
using TaskTrackerDemo.Models;

namespace TaskTrackerDemo.Controllers
{
    public class TasksController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TaskCreateViewModel model)
        {
            // breakpoint on the next line
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            return RedirectToAction(nameof(Success));
        }

        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }
    }
}