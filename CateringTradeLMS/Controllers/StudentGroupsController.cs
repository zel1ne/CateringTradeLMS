using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CateringTradeLMS.Models;

namespace CateringTradeLMS.Controllers
{
    public class StudentGroupsController : Controller
    {
        private readonly CateringTradeCollegeDbContext _context;

        public StudentGroupsController(CateringTradeCollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var groups = await _context.StudentGroups.Include(g => g.Specialty).ToListAsync();
            return View(groups);
        }

        // --- НОВЫЙ МЕТОД: Просмотр студентов группы ---
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var group = await _context.StudentGroups
                .Include(g => g.Specialty)
                .Include(g => g.Students) // Загружаем студентов!
                .FirstOrDefaultAsync(m => m.GroupId == id);

            if (group == null) return NotFound();

            return View(group);
        }
        // 2. СОЗДАНИЕ (Форма)
        public IActionResult Create()
        {
            // Загружаем специальности для выпадающего списка
            ViewData["SpecialtyId"] = new SelectList(_context.Specialties, "SpecialtyId", "Name");
            return View();
        }

        // 2.1 СОЗДАНИЕ (Сохранение)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentGroup studentGroup)
        {
            // Отключаем проверку связанных таблиц, чтобы не было скрытых ошибок
            ModelState.Remove("Specialty");
            ModelState.Remove("Students");
            ModelState.Remove("StudyPlans");

            if (ModelState.IsValid)
            {
                _context.Add(studentGroup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["SpecialtyId"] = new SelectList(_context.Specialties, "SpecialtyId", "Name", studentGroup.SpecialtyId);
            return View(studentGroup);
        }

        // 3. РЕДАКТИРОВАНИЕ (Форма)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var studentGroup = await _context.StudentGroups.FindAsync(id);
            if (studentGroup == null) return NotFound();

            ViewData["SpecialtyId"] = new SelectList(_context.Specialties, "SpecialtyId", "Name", studentGroup.SpecialtyId);
            return View(studentGroup);
        }

        // 3.1 РЕДАКТИРОВАНИЕ (Сохранение)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentGroup studentGroup)
        {
            if (id != studentGroup.GroupId) return NotFound();

            ModelState.Remove("Specialty");
            ModelState.Remove("Students");
            ModelState.Remove("StudyPlans");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(studentGroup);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.StudentGroups.Any(e => e.GroupId == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["SpecialtyId"] = new SelectList(_context.Specialties, "SpecialtyId", "Name", studentGroup.SpecialtyId);
            return View(studentGroup);
        }

        // 4. УДАЛЕНИЕ
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var studentGroup = await _context.StudentGroups
                .Include(g => g.Specialty)
                .FirstOrDefaultAsync(m => m.GroupId == id);

            if (studentGroup == null) return NotFound();

            return View(studentGroup);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var studentGroup = await _context.StudentGroups.FindAsync(id);
            if (studentGroup != null)
            {
                _context.StudentGroups.Remove(studentGroup);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}