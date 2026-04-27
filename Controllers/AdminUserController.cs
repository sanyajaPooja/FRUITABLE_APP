using Microsoft.AspNetCore.Mvc;
using fruitable_app.Models;
using System.Linq;

namespace fruitable_app.Controllers
{
    public class AdminUserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminUserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ SHOW USERS
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var users = _context.Users.ToList();
            return View(users);
        }

        // ✅ DELETE USER (BONUS CODE YAHI LAGANA HAI 🔥)
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _context.Users.Find(id);

            if (user != null)
            {
                // ✅ USER KE ORDERS DELETE
                var orders = _context.Orders.Where(o => o.UserId == id).ToList();

                foreach (var order in orders)
                {
                    var items = _context.OrderItem.Where(i => i.OrderId == order.OrderId);
                    _context.OrderItem.RemoveRange(items);
                }

                _context.Orders.RemoveRange(orders);

                // ✅ USER CART DELETE
                var cart = _context.Cart.Where(c => c.UserId == id);
                _context.Cart.RemoveRange(cart);

                // ✅ USER DELETE
                _context.Users.Remove(user);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}