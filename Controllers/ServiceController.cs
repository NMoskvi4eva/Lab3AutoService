using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab3AutoService.Models; 

namespace Lab3AutoService.Controllers
{
    public class ServiceController : Controller
    {
        private readonly MobileContext _context;

        public ServiceController(MobileContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
{
    ViewData["CurrentFilter"] = searchString;

    // Використання Include для завантаження пов'язаних послуг (Вимога 2)
    var cars = _context.Cars.Include(c => c.WorkOrders).AsQueryable();

    if (!string.IsNullOrEmpty(searchString))
    {
        cars = cars.Where(s => s.Brand != null && s.Brand.Contains(searchString));
    }

    return View(await cars.ToListAsync());
}
    }
}