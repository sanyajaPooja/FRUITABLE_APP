using Microsoft.AspNetCore.Mvc;
using fruitable_app.Models;
using System.Linq;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cart = _context.Cart
            .Where(c => c.UserId == userId.Value)
            .ToList();

        return View(cart);
    }

    [HttpPost]
    public IActionResult AddToCart(int productId, string selectedWeight)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var product = _context.Products.Find(productId);

        if (product == null)
            return NotFound();

        decimal weightValue = Convert.ToDecimal(selectedWeight.Replace("kg", ""));

        var existingItem = _context.Cart.FirstOrDefault(c =>
            c.ProductId == productId &&
            c.UserId == userId.Value &&
            c.SelectedWeight == selectedWeight);

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            var cart = new Cart
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.PricePerKg * weightValue,
                Quantity = 1,
                Image = product.Image,
                SelectedWeight = selectedWeight,
                UserId = userId.Value   // ✅ MOST IMPORTANT FIX
            };

            _context.Cart.Add(cart);
        }

        _context.SaveChanges();

        return RedirectToAction("Index");
    }
    //public IActionResult AddToCart(int id)
    //{
    //    var product = _context.Products.Find(id);

    //    var existingItem = _context.Cart
    //        .FirstOrDefault(c => c.ProductId == id);

    //    if (existingItem != null)
    //    {
    //        existingItem.Quantity++;
    //    }
    //    else
    //    {
    //        Cart cart = new Cart
    //        {
    //            ProductId = product.ProductId,
    //            ProductName = product.ProductName,
    //            Price = product.Price,
    //            Image = product.Image,
    //            Quantity = 1
    //        };

    //        _context.Cart.Add(cart);
    //    }

    //    _context.SaveChanges();
    //    return RedirectToAction("Index");
    //}

    public IActionResult Increase(int id)
    {
        var item = _context.Cart.FirstOrDefault(c => c.CartId == id);

        if (item != null)
        {
            item.Quantity++;
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    public IActionResult Decrease(int id)
    {
        var item = _context.Cart.FirstOrDefault(c => c.CartId == id);

        if (item != null)
        {
            if (item.Quantity > 1)
                item.Quantity--;
            else
                _context.Cart.Remove(item);

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    public IActionResult Remove(int id)
    {
        var item = _context.Cart.FirstOrDefault(c => c.CartId == id);

        if (item != null)
        {
            _context.Cart.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}


//using Microsoft.AspNetCore.Mvc;
//using fruitable_app.Models;

//public class CartController : Controller
//{
//    private readonly ApplicationDbContext _context;

//    public CartController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    public IActionResult Index()
//    {
//        var cart = _context.Cart.ToList();
//        return View(cart);
//    }

//    public IActionResult AddToCart(int id)
//    {
//        var product = _context.Products.Find(id);

//        Cart cart = new Cart
//        {
//            ProductId = product.ProductId,
//            ProductName = product.ProductName,
//            Price = product.Price,
//            Image = product.Image,
//            Quantity = 1
//        };

//        _context.Cart.Add(cart);
//        _context.SaveChanges();

//        return RedirectToAction("Index");
//    }
//    public IActionResult Increase(int id)
//    {
//        var item = _context.Cart.FirstOrDefault(c => c.CartId == id);
//        if (item != null)
//        {
//            item.Quantity++;
//            _context.SaveChanges();
//        }
//        return RedirectToAction("Cart");
//    }

//    public IActionResult Decrease(int id)
//    {
//        var item = _context.Cart.FirstOrDefault(c => c.CartId == id);
//        if (item != null && item.Quantity > 1)
//        {
//            item.Quantity--;
//            _context.SaveChanges();
//        }
//        return RedirectToAction("Cart");
//    }

//    public IActionResult Remove(int id)
//    {
//        var item = _context.Cart.FirstOrDefault(c => c.CartId == id);
//        if (item != null)
//        {
//            _context.Cart.Remove(item);
//            _context.SaveChanges();
//        }
//        return RedirectToAction("Cart");
//    }

//}