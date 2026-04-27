using Microsoft.AspNetCore.Mvc;

namespace fruitable_app.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
