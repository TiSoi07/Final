using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        // GET: User/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // POST: User/Register
        [HttpPost]
        public ActionResult Register(FormCollection collection, User user)
        {
            var username = collection["username"];
            var password = collection["password"];
            var confirmPassword = collection["confirmPassword"];
            var email = collection["email"];
            var phone = collection["phone"];

            // Validate
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(email))
            {
                ViewData["Error"] = "All fields are required!";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewData["Error"] = "Passwords do not match!";
                return View();
            }

            if (db.Users.Any(u => u.username == username))
            {
                ViewData["Error"] = "Username already exists!";
                return View();
            }

            // Gán dữ liệu
            user.username = username;
            user.password_hash = password;
            user.email = email;

            // ⚠️ Gán thêm ngày giờ tạo nếu mô hình không tự động
            user.created_at = DateTime.Now;

            db.Users.InsertOnSubmit(user);
            db.SubmitChanges();

            return RedirectToAction("Login");
        }

        // GET: User/Login
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // POST: User/Login
        [HttpPost]

        public ActionResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.username == username && u.password_hash == password);

            if (user != null)
            {
                Session["User"] = user;  // Lưu lại user cho cả Admin và User
                Session.Timeout = 30;

                if (user.role == "Admin")
                {
                    return RedirectToAction("Index", "admin");  // Điều hướng admin
                }
                else
                {
                    return RedirectToAction("Index", "Home");   //  Điều hướng user thường
                }
            }

            ViewBag.ErrorMessage = "Invalid username or password.";
            return View();
        }


        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "User");
        }
    }
}
