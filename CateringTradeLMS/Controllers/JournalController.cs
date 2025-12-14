using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CateringTradeLMS.Models;

namespace CateringTradeLMS.Controllers
{
    // Доступ только если вошел в систему
    [Authorize]
    public class JournalController : Controller
    {
        private readonly CateringTradeCollegeDbContext _context;

        public JournalController(CateringTradeCollegeDbContext context)
        {
            _context = context;
        }

        // 1. СПИСОК ПРЕДМЕТОВ (Доступен Учителям и Админам)
        public async Task<IActionResult> Index()
        {
            var username = User.Identity.Name;

            // Находим учителя по логину
            var teacher = await _context.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.User.Username == username);

            // Если зашел админ, показываем всё. Если учитель - только его предметы.
            var plansQuery = _context.StudyPlans
                .Include(p => p.Group)
                .Include(p => p.Subject)
                .AsQueryable();

            if (teacher != null)
            {
                // Фильтруем по ID учителя
                plansQuery = plansQuery.Where(p => p.TeacherId == teacher.TeacherId);
            }
            else if (!User.IsInRole("admin"))
            {
                // Если не учитель и не админ (например, студент)
                return Content("У вас нет доступа к журналу преподавателя.");
            }

            return View(await plansQuery.ToListAsync());
        }

        // 2. СТРАНИЦА ВЫСТАВЛЕНИЯ ОЦЕНКИ
        [HttpGet]
        public async Task<IActionResult> SetGrades(int planId)
        {
            var plan = await _context.StudyPlans
                .Include(p => p.Group).ThenInclude(g => g.Students)
                .Include(p => p.Subject)
                .FirstOrDefaultAsync(p => p.PlanId == planId);

            if (plan == null) return NotFound();

            // Загружаем историю оценок для отображения справа
            ViewBag.History = await _context.Grades
                .Include(g => g.Student)
                .Where(g => g.PlanId == planId)
                .OrderByDescending(g => g.GradeDate)
                .Take(20) // Показываем последние 20
                .ToListAsync();

            return View(plan);
        }

        // 3. СОХРАНЕНИЕ ОЦЕНКИ
        [HttpPost]
        public async Task<IActionResult> AddGrade(int planId, int studentId, int gradeValue, string controlType, string comments)
        {
            var grade = new Grade
            {
                PlanId = planId,
                StudentId = studentId,
                GradeValue = gradeValue,
                ControlType = controlType,
                Comments = comments,
                GradeDate = DateTime.Now
            };

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            // Возвращаемся на ту же страницу
            return RedirectToAction("SetGrades", new { planId = planId });
        }
    }
}