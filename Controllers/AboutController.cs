using Microsoft.AspNetCore.Mvc;

namespace fruitable_app.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
