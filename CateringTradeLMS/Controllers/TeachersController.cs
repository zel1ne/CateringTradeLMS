using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CateringTradeLMS.Models;

namespace CateringTradeLMS.Controllers
{
    public class TeachersController : Controller
    {
        private readonly CateringTradeCollegeDbContext _context;

        public TeachersController(CateringTradeCollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Teachers.ToListAsync());
        }
    }
}