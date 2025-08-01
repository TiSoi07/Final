using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AddressController : BaseController
    {
        dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        // GET: Address/Create
        public ActionResult Create(string returnUrl)
        {
            var user = Session["User"] as User;
            if (user == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập để thêm địa chỉ.";
                return RedirectToAction("Login", "User");
            }

            ViewBag.ReturnUrl = returnUrl;
            ViewBag.RecipientName = user.username; // 👈 Hiển thị tên người nhận mặc định

            return View();
        }

        // POST: Address/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Address address, string returnUrl)
        {
            var user = Session["User"] as User;
            if (user == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập để thêm địa chỉ.";
                return RedirectToAction("Login", "User");
            }

            if (ModelState.IsValid)
            {
                address.user_id = user.user_id;
                db.Addresses.InsertOnSubmit(address);
                db.SubmitChanges();

                TempData["Success"] = "Thêm địa chỉ thành công!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Checkout", "Cart");
            }

            // Trả lại view kèm dữ liệu và thông tin người nhận
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.RecipientName = user.username;

            return View(address);
        }
    }
}
