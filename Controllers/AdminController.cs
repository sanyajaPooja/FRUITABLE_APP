using fruitable_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }
    //for contact list
    public IActionResult ContactList()
    {
        var data = _context.Contacts.ToList();
        return View(data);
    }

    public IActionResult Dashboard()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
        {
            return RedirectToAction("Login", "Account");
        }

        var totalUsers = _context.Users.Count();
        var totalOrders = _context.Orders.Count();
        var totalRevenue = _context.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0;

        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalOrders = totalOrders;
        ViewBag.TotalRevenue = totalRevenue;
        ViewBag.TotalSubscribers = _context.Subscriptions.Count();
        ViewBag.RecentSubscribers = _context.Subscriptions
    .OrderByDescending(x => x.Id)
    .Take(5)
    .ToList();
        return View();
    }
    public IActionResult Products()
    {
        var products = _context.Products
    .Include(p => p.Category)
    .ToList();
        //var products = _context.Products
        //    .Include(p => p.CategoryId)
        //    .ToList();

        return View(products);
    }
    // ADD PRODUCT PAGE OPEN
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.Categories,
            "CategoryId", "CategoryName");

        return View();
    }
    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);

        ViewBag.Categories = new SelectList(
            _context.Categories,
            "CategoryId",
            "CategoryName",
            product.CategoryId
        );

        return View(product);
    }
    public IActionResult Category()
    {
        var categories = _context.Categories.ToList();
        return View("~/Views/Category/Index.cshtml", categories);
    }

    //// EDIT (GET)
    //public IActionResult Edit(int id)
    //{
    //    var product = _context.Products.Find(id);
    //    return View(product);
    //}

    [HttpPost]
    public IActionResult Edit(Product model, IFormFile ImageFile)
    {
        var product = _context.Products.Find(model.ProductId);

        if (product != null)
        {
            product.ProductName = model.ProductName;
            product.PricePerKg = model.PricePerKg;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;

            // ✅ IMAGE UPDATE LOGIC
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Path.GetFileName(ImageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(),
                                           "wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                product.Image = "/images/" + fileName;
            }

            _context.SaveChanges();
        }

        return RedirectToAction("Products", "Admin");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
        return RedirectToAction("Products", "Admin");
    }
}