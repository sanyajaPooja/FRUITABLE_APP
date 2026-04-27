using Microsoft.AspNetCore.Mvc;
using fruitable_app.Models;
using System.Linq;

public class SubscriptionController : Controller
{
    private readonly ApplicationDbContext _context;

    public SubscriptionController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Subscribe(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            TempData["Message"] = "Please enter your registered email";
            return RedirectToAction("Index", "Home");
        }

        // ✅ CHECK ALREADY EXISTS
        var exists = _context.Subscriptions
            .FirstOrDefault(x => x.Email == email);

        if (exists != null)
        {
            TempData["Message"] = "Email already subscribed!";
            return RedirectToAction("Index", "Home");
        }

        // ✅ SAVE
        Subscription sub = new Subscription
        {
            Email = email
        };

        _context.Subscriptions.Add(sub);
        _context.SaveChanges();

        TempData["Message"] = "Subscribed successfully!";
        return RedirectToAction("Index", "Home");
    }
}