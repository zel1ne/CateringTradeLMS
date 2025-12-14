using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CateringTradeLMS.Models;
using System.Diagnostics;

namespace CateringTradeLMS.Controllers
{
    public class HomeController : Controller
    {
        // ВАЖНО: Здесь тоже меняем на CateringTradeCollegeDbContext (без подчеркивания)
        private readonly CateringTradeCollegeDbContext _context;

        public HomeController(CateringTradeCollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.StudentCount = await _context.Students.CountAsync();
            ViewBag.TeacherCount = await _context.Teachers.CountAsync();
            ViewBag.GroupCount = await _context.StudentGroups.CountAsync();

            var recentGrades = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Plan).ThenInclude(p => p.Subject)
                .OrderByDescending(g => g.GradeDate)
                .Take(5)
                .ToListAsync();

            return View(recentGrades);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Если у вас есть класс ErrorViewModel, оставьте этот метод, если нет - можно удалить
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}