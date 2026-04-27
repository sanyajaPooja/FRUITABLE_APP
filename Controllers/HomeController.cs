using System.Diagnostics;
using fruitable_app.Models;

using Microsoft.AspNetCore.Mvc;

namespace fruitable_app.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.Take(8).ToList();
            return View(products);
        }
    }
}
