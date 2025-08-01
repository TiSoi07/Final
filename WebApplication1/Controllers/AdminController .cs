using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AdminController : BaseController
    {

        protected dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        public ActionResult Index()
        {
            var user = Session["User"] as User;
            if (user == null || user.role != "Admin")
            {
                return RedirectToAction("Login", "User", new { area = "" });
            }

            // Dữ liệu thống kê
            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.TotalUsers = db.Users.Count();

            return View();
        }

    }
}