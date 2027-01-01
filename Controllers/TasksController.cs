using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ad_asg1_niveethita.Data;
using ad_asg1_niveethita.Models;

namespace ad_asg1_niveethita.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tasks
        // GET: Tasks
        public async Task<IActionResult> Index(Guid? courseid, TaskStatusOption? status)
        {
            var tasks = _context.Tasks.Include(t => t.Course).AsQueryable();

            if (courseid != null)
                tasks = tasks.Where(t => t.courseid == courseid);

            if (status != null)
                tasks = tasks.Where(t => t.status == status);

            ViewBag.CourseList = new SelectList(_context.Courses, "id", "coursecode", courseid);

            return View(await tasks.ToListAsync());
        }

        // GET: Tasks/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks
                .Include(t => t.Course)
                .FirstOrDefaultAsync(m => m.id == id);

            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }

        // GET: Tasks/Create
        public IActionResult Create()
        {
            ViewData["courseid"] = new SelectList(
                _context.Courses, "id", "coursecode");

            return View();
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("taskname,courseid,description,duedate,status,urgency")]
            TaskItem taskItem)
        {
            if (ModelState.IsValid)
            {
                taskItem.id = Guid.NewGuid();

                _context.Add(taskItem);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["courseid"] = new SelectList(
                _context.Courses, "id", "coursecode", taskItem.courseid);

            return View(taskItem);
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks.FindAsync(id);

            if (taskItem == null)
            {
                return NotFound();
            }

            ViewData["courseid"] = new SelectList(
                _context.Courses, "id", "coursecode", taskItem.courseid);

            return View(taskItem);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            Guid id,
            [Bind("id,taskname,courseid,description,duedate,status,urgency")]
            TaskItem taskItem)
        {
            if (id != taskItem.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(taskItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskItemExists(taskItem.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["courseid"] = new SelectList(
                _context.Courses, "id", "coursecode", taskItem.courseid);

            return View(taskItem);
        }

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskItem = await _context.Tasks
                .Include(t => t.Course)
                .FirstOrDefaultAsync(m => m.id == id);

            if (taskItem == null)
            {
                return NotFound();
            }

            return View(taskItem);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var taskItem = await _context.Tasks.FindAsync(id);

            if (taskItem != null)
            {
                _context.Tasks.Remove(taskItem);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool TaskItemExists(Guid id)
        {
            return _context.Tasks.Any(e => e.id == id);
        }
    }
}
