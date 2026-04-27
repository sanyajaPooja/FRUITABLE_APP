using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using fruitable_app.Models;

public class OrderController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrderController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ✅ CHECKOUT PAGE
    public IActionResult Checkout()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cartItems = _context.Cart
            .Where(c => c.UserId == userId.Value)
            .ToList();

        // ✅ DEBUG CHECK
        if (cartItems == null || cartItems.Count == 0)
        {
            ViewBag.Message = "Cart is empty";
        }

        return View(cartItems);
    }

    // ✅ PLACE ORDER
    //[HttpPost]
    //public IActionResult PlaceOrder(string name, string address, string phone)
    //{
    //    int? userId = HttpContext.Session.GetInt32("UserId");

    //    if (userId == null)
    //    {
    //        return RedirectToAction("Login", "Account");
    //    }

    //    var cartItems = _context.Cart
    //        .Where(c => c.UserId == userId.Value)
    //        .ToList();

    //    if (cartItems == null || cartItems.Count == 0)
    //    {
    //        TempData["Error"] = "Cart is empty!";
    //        return RedirectToAction("Checkout");
    //    }

    //    decimal grandTotal = cartItems.Sum(x => x.Price * x.Quantity);

    //    var order = new Order
    //    {
    //        UserId = userId.Value,
    //        Name = name,
    //        Address = address,
    //        Phone = phone,
    //        TotalAmount = grandTotal,
    //        Status = "Pending",
    //        OrderDate = DateTime.Now,
    //        OrderItems = new List<OrderItem>()
    //    };

    //    foreach (var item in cartItems)
    //    {
    //        order.OrderItems.Add(new OrderItem
    //        {
    //            ProductId = item.ProductId,
    //            ProductName = item.ProductName,
    //            Image = item.Image,
    //            Price = item.Price, // ✅ FIX (price per item)
    //            Quantity = item.Quantity,
    //            SelectedWeight = item.SelectedWeight
    //        });
    //    }

    //    _context.Orders.Add(order);

    //    // ✅ CLEAR CART
    //    _context.Cart.RemoveRange(cartItems);

    //    _context.SaveChanges();

    //    return RedirectToAction("OrderSuccess", new { id = order.OrderId });
    //}

    [HttpPost]
    public IActionResult PlaceOrder(string address, string phone)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cartItems = _context.Cart
            .Where(c => c.UserId == userId.Value)
            .ToList();

        if (cartItems == null || cartItems.Count == 0)
        {
            TempData["Error"] = "Cart is empty!";
            return RedirectToAction("Checkout");
        }

        decimal grandTotal = cartItems.Sum(x => x.Price * x.Quantity);

        var order = new Order
        {
            UserId = userId.Value,
            Name = HttpContext.Session.GetString("FullName"),
            Address = address,
            Phone = phone,
            TotalAmount = grandTotal,
            Status = "Pending",
            OrderDate = DateTime.Now,
            OrderItems = new List<OrderItem>()
        };

        foreach (var item in cartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Image = item.Image,
                Price = item.Price,
                Quantity = item.Quantity,
                SelectedWeight = item.SelectedWeight
            });
        }

        _context.Orders.Add(order);
        _context.Cart.RemoveRange(cartItems);
        _context.SaveChanges();

        return RedirectToAction("OrderSuccess", new { id = order.OrderId });
    }

    // ✅ SUCCESS PAGE
    public IActionResult OrderSuccess(int id)
    {
        var order = _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefault(o => o.OrderId == id);

        return View(order);
    }

    // ✅ USER ORDERS
    public IActionResult Orders()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var orders = _context.Orders
            .Where(o => o.UserId == userId.Value)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        return View(orders);
    }
}



















//using Microsoft.AspNetCore.Mvc;
//using fruitable_app.Models;

//public class OrderController : Controller
//{
//    private readonly ApplicationDbContext _context;

//    public OrderController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    public IActionResult Orders()
//    {
//        var orders = _context.OrderItem.ToList();
//        return View(orders);
//    }
//}