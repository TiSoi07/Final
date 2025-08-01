using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class BaseController : Controller
    {
        protected dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Nhóm danh mục Mỹ phẩm
            ViewBag.Categories1 = db.Categories
                .Where(c => c.category_name == "Skin Care"
                         || c.category_name == "Makeup"
                         || c.category_name == "Hair Care"
                         || c.category_name == "Fragrance"
                         || c.category_name == "Body Care")
                .ToList();

            // Nhóm danh mục Đồ điện tử
            ViewBag.Categories2 = db.Categories
                .Where(c => c.category_name == "Smartphones"
                         || c.category_name == "Laptops"
                         || c.category_name == "Tablets"
                         || c.category_name == "Accessories"
                         || c.category_name == "Cameras")
                .ToList();

            base.OnActionExecuting(filterContext);
        }

        protected void LogEvent(string eventType, int? productId = null, int? categoryId = null, string categoryCode = null, string brand = null, decimal? price = null)
        {
            var user = Session["User"] as User;

            var ev = new Event
            {
                event_time = DateTime.Now,
                event_type = eventType,
                product_id = productId,
                category_id = categoryId,
                category_code = categoryCode,
                brand = brand,
                price = price,
                user_id = user?.user_id,
                user_session = Session.SessionID
            };

            db.Events.InsertOnSubmit(ev);
            db.SubmitChanges();
        }
    }
}
