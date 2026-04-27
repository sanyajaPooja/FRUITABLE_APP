using fruitable_app.Models;
using fruitable_app.Services;
using fruitable_app.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace fruitable.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }


        // LOGIN PAGE
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // ✅ ADMIN LOGIN
            if (model.Email == "badmin@rku.ac.in" &&
                model.Password == "123456" &&
                model.Role == "Admin")
            {
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("UserName", "Admin");

                return RedirectToAction("Dashboard", "Admin");
            }

            // ✅ USER LOGIN
            var user = _context.Users
                .FirstOrDefault(x => x.Email == model.Email && x.Password == model.Password);

            if (user != null)
            {
                // ✅ SESSION SAVE
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("FullName", user.FullName ?? "");
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("Role", "User");

                // ✅ REMEMBER ME (COOKIE)
                if (model.RememberMe)
                {
                    CookieOptions option = new CookieOptions
                    {
                        Expires = DateTime.Now.AddDays(7)
                    };

                    Response.Cookies.Append("UserEmail", model.Email, option);
                }
                else
                {
                    Response.Cookies.Delete("UserEmail");
                }

                return RedirectToAction("Index", "Home");
            }

            // ❌ INVALID LOGIN
            ViewBag.Error = "Invalid Email or Password";
            return View(model);
        }

        //LOgout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ✅ FORGOT PASSWORD PAGE
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                ViewBag.Message = "Email not found";
                return View();
            }

            // ✅ Generate OTP
            Random rnd = new Random();
            string otp = rnd.Next(100000, 999999).ToString();

            user.ResetOTP = otp;
            user.OTPExpiry = DateTime.Now.AddMinutes(5);

            _context.SaveChanges();

            // ✅ SEND EMAIL (REAL OTP)
            EmailService emailService = new EmailService();
            emailService.SendOtp(email, otp);

            // ❌ REMOVE DEMO OTP
            TempData["Email"] = email;

            return RedirectToAction("VerifyOTP");
        }

        // ✅ OTP Verification Page
        public IActionResult VerifyOTP()
        {
            ViewBag.Email = TempData["Email"];
            return View();
        }
        [HttpPost]
        public IActionResult VerifyOTP(string email, string otp)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null || user.ResetOTP != otp || user.OTPExpiry < DateTime.Now)
            {
                ViewBag.Message = "Invalid or expired OTP";
                return View();
            }

            TempData["ResetEmail"] = email;
            return RedirectToAction("ResetPassword");
        }

        // ✅ Reset Password Page
        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string newPassword)
        {
            var email = TempData["ResetEmail"]?.ToString();

            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user != null)
            {
                user.Password = newPassword;
                user.ResetOTP = null;
                user.OTPExpiry = null;

                _context.SaveChanges();
            }

            return RedirectToAction("Login");
        }

        //// LOGIN POST
        //[HttpPost]
        //public IActionResult Login(LoginModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Admin Login
        //        if (model.Email == "admin@rku.ac.in" &&
        //            model.Password == "123456" &&
        //            model.Role == "Admin")
        //        {
        //            return RedirectToAction("Dashboard", "Admin");
        //        }

        //        // User Login
        //        var user = _context.Users
        //            .FirstOrDefault(x => x.Email == model.Email && x.Password == model.Password);

        //        if (user != null)
        //        {
        //            return RedirectToAction("Index", "Home");
        //        }

        //        ViewBag.Error = "Invalid Email or Password";
        //    }

        //    return View(model);
        //}

        // REGISTER PAGE
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                AppUser user = new AppUser()
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = model.Password
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(model);
        }


        //public IActionResult Register()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Register(AppUser user)
        //{
        //    _context.Users.Add(user);
        //    _context.SaveChanges();
        //    return RedirectToAction("Login");
        //}

        //public IActionResult Login()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Login(string email, string password, string role)
        //{
        //    if (role == "Admin")
        //    {
        //        var admin = _context.Admins
        //            .FirstOrDefault(x => x.Email == "admin@rku.ac.in" && x.Password == "123456");

        //        if (admin != null)
        //            return RedirectToAction("Dashboard", "Admin");
        //    }

        //    if (role == "User")
        //    {
        //        var user = _context.Users
        //            .FirstOrDefault(x => x.Email == email && x.Password == password);

        //        if (user != null)
        //            return RedirectToAction("Index", "Home");
        //    }

        //    ViewBag.Error = "Invalid Login";
        //    return View();
        //}

        ////Profile Page
        //public IActionResult Profile()
        //{
        //    int? userId = HttpContext.Session.GetInt32("UserId");

        //    if (userId == null)
        //        return RedirectToAction("Login");

        //    var user = _context.Users.Find(userId);

        //    if (user == null)
        //        return NotFound();

        //    var model = new ProfileViewModel
        //    {
        //        UserId = user.UserId,
        //        FullName = user.FullName,
        //        Email = user.Email,
        //        Phone = user.Phone,
        //        ProfileImage = user.ProfileImage
        //    };

        //    return View(model);
        //}

        //[HttpPost]
        //public IActionResult Profile(ProfileViewModel model)
        //{
        //    int? userId = HttpContext.Session.GetInt32("UserId");

        //    if (userId == null)
        //        return RedirectToAction("Login");

        //    var user = _context.Users.Find(userId);

        //    if (user == null)
        //        return NotFound();

        //    // ✅ UPDATE BASIC INFO
        //    user.FullName = model.FullName;
        //    user.Email = model.Email;
        //    user.Phone = model.Phone;

        //    // ✅ UPDATE PASSWORD (IF FILLED)
        //    if (!string.IsNullOrEmpty(model.OldPassword))
        //    {
        //        if (user.Password != model.OldPassword)
        //        {
        //            ViewBag.Error = "Old password is incorrect";
        //            return View(model);
        //        }

        //        if (model.NewPassword != model.ConfirmPassword)
        //        {
        //            ViewBag.Error = "New password and confirm password do not match";
        //            return View(model);
        //        }

        //        user.Password = model.NewPassword;
        //    }

        //    _context.SaveChanges();

        //    // ✅ UPDATE SESSION NAME
        //    HttpContext.Session.SetString("FullName", user.FullName);

        //    ViewBag.Success = "Profile updated successfully";

        //    return View(model);
        //}


        //Profile Page
        // Profile Page
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login");

            var user = _context.Users.Find(userId);

            if (user == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                ProfileImage = user.ProfileImage   // ✅ correct
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login");

            var user = _context.Users.Find(userId);

            if (user == null)
                return NotFound();

            // ✅ UPDATE BASIC INFO
            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Phone = model.Phone;

            // ✅ IMAGE UPLOAD
            if (model.ProfileImageFile != null)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                // old image delete (optional but recommended)
                if (!string.IsNullOrEmpty(user.ProfileImage))
                {
                    string oldPath = Path.Combine(uploadsFolder, user.ProfileImage);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ProfileImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImageFile.CopyToAsync(stream);
                }

                user.ProfileImage = fileName;
            }

            // ✅ UPDATE PASSWORD (IF FILLED)
            if (!string.IsNullOrEmpty(model.OldPassword))
            {
                if (user.Password != model.OldPassword)
                {
                    ViewBag.Error = "Old password is incorrect";
                    return View(model);
                }

                if (model.NewPassword != model.ConfirmPassword)
                {
                    ViewBag.Error = "New password and confirm password do not match";
                    return View(model);
                }

                user.Password = model.NewPassword;
            }

            _context.SaveChanges();

            // ✅ UPDATE SESSION NAME
            HttpContext.Session.SetString("FullName", user.FullName);

            ViewBag.Success = "Profile updated successfully";

            // updated image show karne ke liye
            model.ProfileImage = user.ProfileImage;

            return View(model);
        }
    }
}