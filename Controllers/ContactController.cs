using fruitable_app.Models;
using Microsoft.AspNetCore.Mvc;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContactController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Show Form
    public IActionResult Index()
    {
        return View();
    }

    // Save Data
    [HttpPost]
    public IActionResult Index(Contact model)
    {
        if (ModelState.IsValid)
        {
            _context.Contacts.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(model);
    }
}