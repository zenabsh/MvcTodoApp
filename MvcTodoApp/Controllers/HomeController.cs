using Microsoft.AspNetCore.Mvc;
using MvcTodoApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcTodoApp.Controllers
{
    public class HomeController : Controller
    {
        // ŞÇÆãÉ ãÍÇßÇÉ áŞÇÚÏÉ ÇáÈíÇäÇÊ (İí ÇáĞÇßÑÉ)
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "ÊÏÑÈ Úáì MVC Design Pattern", IsComplete = false },
            new TaskItem { Id = 2, Title = "ÊÏÑÈ Úáì N-tier Architecture", IsComplete = false },
            new TaskItem { Id = 3, Title = "ÊÏÑÈ Úáì ÇÓÊÎÏÇã git", IsComplete = false },
        };

        /// <summary>
        /// íÚÑÖ ÇáŞÇÆãÉ ÇáÑÆíÓíÉ ááãåÇã
        /// </summary>
        public IActionResult Index()
        {
            return View(tasks);
        }

        /// <summary>
        /// ÅÖÇİÉ ãåãÉ ÌÏíÏÉ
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
        /// ÊÚííä ãåãÉ ßãßÊãáÉ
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
        /// ÊÚÏíá ÚäæÇä ÇáãåãÉ
        /// </summary>
        [HttpPost]
        public IActionResult EditTask(int id, string newTitle)
        {
            // 1. ÇÈÍË Úä ÇáãåãÉ ÈÇÓÊÎÏÇã id
            var task = tasks.FirstOrDefault(t => t.Id == id);

            // 2. ÊÃßÏ ãä Ãä ÇáãåãÉ ãæÌæÏÉ æÃä newTitle ÛíÑ İÇÑÛ
            if (task != null && !string.IsNullOrEmpty(newTitle))
            {
                // 3. ÚÏøá ÚäæÇä ÇáãåãÉ
                task.Title = newTitle;
            }

            return RedirectToAction("Index");
        }
    }
}