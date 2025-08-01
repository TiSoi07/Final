using System;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class BaseController : Controller
    {
        protected dbWebOnlineDataContext db = new dbWebOnlineDataContext();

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
