using fruitable_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace fruitable_app.Controllers
{
    public class AdminOrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ SHOW ALL ORDERS
        public IActionResult Index()
        {
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // ✅ CHANGE STATUS
        [HttpPost]
        public IActionResult UpdateStatus(int orderId, string status)
        {
            var order = _context.Orders.Find(orderId);

            if (order != null)
            {
                order.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("Index","AdminOrder");
        }


        // ✅ DELETE ORDER
        public IActionResult Delete(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderId == id);

            if (order != null)
            {
                // पहले items delete करो
                _context.OrderItem.RemoveRange(order.OrderItems);

                // फिर order delete
                _context.Orders.Remove(order);

                _context.SaveChanges();
            }

            return RedirectToAction("Index","AdminOrder");
        }

        //public IActionResult Index()
        //{
        //    var orders = _context.OrderItem.ToList();
        //    return View(orders);
        //}

    }
}