using Microsoft.AspNetCore.Mvc;
using MvcTodoApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcTodoApp.Controllers
{
    public class HomeController : Controller
    {
        // ﬁ«∆„… „Õ«ﬂ«… ·ﬁ«⁄œ… «·»Ì«‰«  (›Ì «·–«ﬂ—…)
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = " œ—» ⁄·Ï MVC Design Pattern", IsComplete = false },
            new TaskItem { Id = 2, Title = " œ—» ⁄·Ï N-tier Architecture", IsComplete = false },
            new TaskItem { Id = 3, Title = " œ—» ⁄·Ï «” Œœ«„ git", IsComplete = false },
        };

        /// <summary>
        /// Ì⁄—÷ «·ﬁ«∆„… «·—∆Ì”Ì… ··„Â«„
        /// </summary>
        public IActionResult Index()
        {
            return View(tasks);
        }

        /// <summary>
        /// ≈÷«›… „Â„… ÃœÌœ…
        /// </summary>
        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                int newId = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;
                var newTask = new TaskItem { Id = newId, Title = title, IsComplete = false };
                tasks.Add(newTask);
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        ///  ⁄ÌÌ‰ „Â„… ﬂ„ﬂ „·…
        /// </summary>
        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
                task.IsComplete = true;
            return RedirectToAction("Index");
        }

        /// <summary>
        ///  ⁄œÌ· ⁄‰Ê«‰ «·„Â„…
        /// </summary>
        [HttpPost]
        public IActionResult EditTask(int id, string newTitle)
        {
            // «»ÕÀ ⁄‰ «·„Â„… »«” Œœ«„ id
            var task = tasks.FirstOrDefault(t => t.Id == id);

            //  √ﬂœ „‰ √‰ «·„Â„… „ÊÃÊœ… Ê√‰ newTitle €Ì— ›«—€
            if (task != null && !string.IsNullOrWhiteSpace(newTitle))
            {
                // ⁄œ¯· ⁄‰Ê«‰ «·„Â„…
                task.Title = newTitle;
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Õ–› „Â„…
        /// </summary>
        
    }
}