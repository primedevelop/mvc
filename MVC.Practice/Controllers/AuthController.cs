using Microsoft.AspNetCore.Mvc;
using MVC.Practice.Models.Auth;
using System.Reflection.Metadata.Ecma335;

namespace MVC.Practice.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            var user = HttpContext.Session.GetString("UserName");

            if (!string.IsNullOrEmpty(user))
            {
                if (user == "admin")
                {
                    return RedirectToAction("Index", "Dashboard");
                }

                return RedirectToAction("AddEmployee", "Employees");
            }

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "login");
        }

        // POST: /Auth/Login
        [HttpPost]
        public IActionResult Login(LoginModel login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }

            // Admin Login
            if (login.UserName == "admin" && login.Password == "admin")
            {
                HttpContext.Session.SetString("UserName", login.UserName);
                return RedirectToAction("Index", "Dashboard");
            }

            // Other Users
            return RedirectToAction("AddEmployee", "Employees");
        }
    }
}
