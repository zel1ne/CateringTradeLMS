using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CateringTradeLMS.Models;

namespace CateringTradeLMS.Controllers
{
    public class StudentsController : Controller
    {
        private readonly CateringTradeCollegeDbContext _context;

        public StudentsController(CateringTradeCollegeDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.Group)
                .ToListAsync();
            return View(students);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            // Загружаем список групп. Если групп нет, список будет пустым.
            ViewData["GroupId"] = new SelectList(_context.StudentGroups, "GroupId", "GroupName");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            // --- ВАЖНОЕ ИСПРАВЛЕНИЕ ---
            // Мы говорим системе: "Не проверяй эти поля, они заполнятся автоматически или не нужны сейчас"
            ModelState.Remove("Group");
            ModelState.Remove("User");
            ModelState.Remove("Grades");
            ModelState.Remove("Attendances");
            // ---------------------------

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Если произошла ошибка, снова загружаем список групп, чтобы он не пропал
            ViewData["GroupId"] = new SelectList(_context.StudentGroups, "GroupId", "GroupName", student.GroupId);
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            ViewData["GroupId"] = new SelectList(_context.StudentGroups, "GroupId", "GroupName", student.GroupId);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentId) return NotFound();

            // --- ВАЖНОЕ ИСПРАВЛЕНИЕ ---
            ModelState.Remove("Group");
            ModelState.Remove("User");
            ModelState.Remove("Grades");
            ModelState.Remove("Attendances");
            // ---------------------------

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GroupId"] = new SelectList(_context.StudentGroups, "GroupId", "GroupName", student.GroupId);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.Group)
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.StudentId == id);
        }
    }
}