using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CatAdoptionProject.Data;
using CatAdoptionProject.Models;

namespace CatAdoptionProject.Controllers
{
    public class CatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // صفحة عرض الجدول
        public async Task<IActionResult> Index()
        {
            var cats = await _context.Cats.ToListAsync();
            return View(cats);
        }

        // صفحة الإضافة
        public IActionResult Create()
        {
            return View();
        }

        // كود الحفظ في قاعدة البيانات
        [HttpPost]
        public async Task<IActionResult> Create(Cat cat)
        {
            // سنعطي قيم افتراضية إذا كانت فارغة لتجنب رفض قاعدة البيانات
            if (string.IsNullOrEmpty(cat.Description)) cat.Description = "لا يوجد وصف";
            if (string.IsNullOrEmpty(cat.ImagePath)) cat.ImagePath = "default.jpg";

            _context.Cats.Add(cat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

