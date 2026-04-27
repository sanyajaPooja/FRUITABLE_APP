using fruitable_app.Models;
using Microsoft.AspNetCore.Mvc;

namespace fruitable_app.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var cat = _context.Categories.Find(id);

            if (cat != null)
            {
                _context.Categories.Remove(cat);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
