using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EventController : Controller
    {
        dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        [HttpPost]
        public void Track()
        {
            var user = Session["User"] as User;

            using (var reader = new StreamReader(Request.InputStream))
            {
                var json = reader.ReadToEnd();
                var data = JsonConvert.DeserializeObject<dynamic>(json);

                string eventType = data.eventType;
                int? productId = data.productId;

                var product = db.Products.FirstOrDefault(p => p.product_id == productId);

                var ev = new Event
                {
                    event_time = DateTime.Now,
                    event_type = eventType,
                    user_id = user?.user_id,
                    user_session = Session.SessionID,
                    product_id = productId,
                    category_id = product?.category_id,
                    category_code = product?.Category?.category_code,
                    brand = product?.brand_name,
                    price = product?.price ?? 0
                };

                db.Events.InsertOnSubmit(ev);
                db.SubmitChanges();
            }
        }
    }
}