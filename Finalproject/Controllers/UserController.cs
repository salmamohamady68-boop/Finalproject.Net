using Finalproject.Context;
using Finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Finalproject.Controllers
{
    public class UserController : Controller
    {
        MyContext db = new MyContext();

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();

                // بعد التسجيل يروح على الصفحة الرئيسية
                return RedirectToAction("Login");
            }

            return View(user);
        }

        // ============= Login =============
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                return RedirectToAction("Index", "Product");
            }

            ViewBag.Error = "Invalid Email or Password!";
            return View();
        }
    }
}
