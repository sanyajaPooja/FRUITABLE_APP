using fruitable_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }

    // USER SIDE SHOP PAGE
    public IActionResult Index()
    {
        var products = _context.Products
            .Include(p => p.Category)
            .ToList();
        return View(products);

    }

    //public IActionResult Shop()
    //{
    //    var products = _context.Products.ToList();
    //    return View(products);
    //}

    // ADMIN MANAGE PRODUCT PAGE
    public IActionResult Product()
    {
        var products = _context.Products
            .Include(p => p.Category)
            .ToList();

        return View(products);
    }

    // OPEN ADD PRODUCT PAGE
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(
            _context.Categories,
            "CategoryId",
            "CategoryName"
        );

        return View();
    }

    // SAVE PRODUCT
    [HttpPost]
    public IActionResult Create(Product product, IFormFile ImageFile)
    {
        if (ImageFile != null)
        {
            string fileName = Path.GetFileName(ImageFile.FileName);

            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images",
                fileName
            );

            using (var stream = new FileStream(path, FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }

            product.Image = "/images/" + fileName;
        }

        _context.Products.Add(product);
        _context.SaveChanges();

        // ADMIN PRODUCT PAGE
        return RedirectToAction("Products","Admin");
    }
   
   public IActionResult Details(int id)
   {
       var product = _context.Products
          .Include(p => p.Category)
          .FirstOrDefault(p => p.ProductId == id);
        
            if (product == null)
        {
        return NotFound();
        }

        return View(product);
    }
}




//using fruitable_app.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using System.Linq;

//public class ProductController : Controller
//{
//    private readonly ApplicationDbContext _context;

//    public ProductController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    public IActionResult Index()
//    {
//        var products = _context.Products.ToList();
//        return View(products);
//    }
//    public IActionResult Create()
//    {
//        ViewBag.Categories = new SelectList(_context.Categories,
//            "CategoryId", "CategoryName");

//        return View();
//    }
//    [HttpPost]
//    public IActionResult Create(Product product, IFormFile ImageFile)
//    {
//        if (ImageFile != null)
//        {
//            string fileName = Path.GetFileName(ImageFile.FileName);
//            string path = Path.Combine(Directory.GetCurrentDirectory(),
//                "wwwroot/images", fileName);

//            using (var stream = new FileStream(path, FileMode.Create))
//            {
//                ImageFile.CopyTo(stream);
//            }

//            product.Image = "/images/" + fileName;
//        }

//        _context.Products.Add(product);
//        _context.SaveChanges();

//        return RedirectToAction("Products");
//    }


//    public IActionResult Edit(int id)
//    {
//        var product = _context.Products.Find(id);

//        ViewBag.Categories = new SelectList(
//            _context.Categories,
//            "CategoryId",
//            "CategoryName",
//            product.CategoryId
//        );

//        return View(product);
//    }
//    [HttpPost]
//    public IActionResult Edit(Product product, IFormFile ImageFile)
//    {
//        if (ImageFile != null)
//        {
//            string fileName = Path.GetFileName(ImageFile.FileName);

//            string path = Path.Combine(
//                Directory.GetCurrentDirectory(),
//                "wwwroot/images",
//                fileName
//            );

//            using (var stream = new FileStream(path, FileMode.Create))
//            {
//                ImageFile.CopyTo(stream);
//            }

//            product.Image = "/images/" + fileName;
//        }

//        _context.Products.Update(product);
//        _context.SaveChanges();

//        return RedirectToAction("Products", "Admin");
//    }
//}