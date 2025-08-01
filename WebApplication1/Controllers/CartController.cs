using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CartController : BaseController
    {
        dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        // Hiển thị giỏ hàng
        public ActionResult Index()
        {
            var user = Session["User"] as User;
            var session = Session.SessionID;

            Cart cart = null;

            if (user != null)
                cart = db.Carts.FirstOrDefault(c => c.user_id == user.user_id);
            else
                cart = db.Carts.FirstOrDefault(c => c.user_session == session);

            if (cart == null)
                return View(new List<CartItemViewModel>());

            var items = db.CartItems.Where(ci => ci.cart_id == cart.cart_id).ToList();

            var viewModel = items.Select(ci => new CartItemViewModel
            {
                cart_item_id = (int)ci.cart_item_id,
                quantity = (int)ci.quantity,
                Product = db.Products.FirstOrDefault(p => p.product_id == ci.product_id)
            }).ToList();

            return View(viewModel);
        }

        // ✅ Thêm sản phẩm vào giỏ hàng – YÊU CẦU ĐĂNG NHẬP
        public ActionResult AddToCart(int productId)
        {
            var user = Session["User"] as User;
            if (user == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Login", "User");
            }

            var product = db.Products.FirstOrDefault(p => p.product_id == productId);
            if (product == null)
                return HttpNotFound();

            var cart = db.Carts.FirstOrDefault(c => c.user_id == user.user_id);

            if (cart == null)
            {
                cart = new Cart
                {
                    user_id = user.user_id,
                    user_session = Session.SessionID
                };
                db.Carts.InsertOnSubmit(cart);
                db.SubmitChanges();
            }

            var item = db.CartItems.FirstOrDefault(ci => ci.cart_id == cart.cart_id && ci.product_id == productId);
            if (item != null)
            {
                item.quantity += 1;
            }
            else
            {
                db.CartItems.InsertOnSubmit(new CartItem
                {
                    cart_id = cart.cart_id,
                    product_id = productId,
                    quantity = 1
                });
            }

            // Ghi log
            LogEvent(
                eventType: "AddToCart",
                productId: (int?)product.product_id,
                categoryId: (int?)product.category_id,
                categoryCode: product.Category?.category_code,
                brand: product.brand_name,
                price: product.price
            );

            db.SubmitChanges();

            return RedirectToAction("Index", "Cart");
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public ActionResult RemoveItem(int id)
        {
            var item = db.CartItems.FirstOrDefault(ci => ci.cart_item_id == id);
            if (item != null)
            {
                db.CartItems.DeleteOnSubmit(item);
                db.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng
        [HttpPost]
        public ActionResult UpdateQuantity(int cartItemId, int quantity)
        {
            var item = db.CartItems.FirstOrDefault(ci => ci.cart_item_id == cartItemId);
            if (item != null && quantity > 0)
            {
                item.quantity = quantity;
                db.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        // Trang thanh toán
        public ActionResult Checkout()
        {
            var user = Session["User"] as User;
            if (user == null)
                return RedirectToAction("Login", "User");

            var cart = db.Carts.FirstOrDefault(c => c.user_id == user.user_id);
            if (cart == null)
                return RedirectToAction("Index");

            var cartItems = db.CartItems
                .Where(ci => ci.cart_id == cart.cart_id)
                .Select(ci => new CartItemViewModel
                {
                    cart_item_id = (int)ci.cart_item_id,
                    Product = ci.Product,
                    quantity = (int)ci.quantity
                }).ToList();

            ViewBag.Total = cartItems.Sum(i => (i.Product?.price ?? 0) * i.quantity);

            var addresses = db.Addresses.Where(a => a.user_id == user.user_id).ToList();
            ViewBag.Addresses = new SelectList(addresses, "address_id", "street");

            return View(cartItems);
        }

        // Đặt hàng
        [HttpPost]
        public ActionResult PlaceOrder(int? shippingAddressId)
        {
            var user = Session["User"] as User;
            if (user == null)
                return RedirectToAction("Login", "User");

            if (shippingAddressId == null)
            {
                TempData["Error"] = "Vui lòng chọn địa chỉ giao hàng.";
                return RedirectToAction("Checkout");
            }

            var cart = db.Carts.FirstOrDefault(c => c.user_id == user.user_id);
            if (cart == null)
                return RedirectToAction("Index");

            var cartItems = db.CartItems.Where(ci => ci.cart_id == cart.cart_id).ToList();
            if (!cartItems.Any())
                return RedirectToAction("Index");

            decimal totalAmount = (decimal)cartItems.Sum(i => (i.Product?.price ?? 0) * i.quantity);

            var order = new Order
            {
                user_id = user.user_id,
                order_date = DateTime.Now,
                status = "Pending",
                total_amount = totalAmount,
                shipping_address_id = shippingAddressId.Value
            };

            db.Orders.InsertOnSubmit(order);
            db.SubmitChanges();

            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    order_id = order.order_id,
                    product_id = item.product_id,
                    quantity = item.quantity,
                    unit_price = item.Product?.price ?? 0
                };
                db.OrderItems.InsertOnSubmit(orderItem);

                LogEvent(
                    eventType: "PlaceOrder",
                    productId: (int?)item.product_id,
                    categoryId: (int?)item.Product?.category_id,
                    categoryCode: item.Product?.Category?.category_code,
                    brand: item.Product?.brand_name,
                    price: item.Product?.price
                );
            }

            db.CartItems.DeleteAllOnSubmit(cartItems);
            db.Carts.DeleteOnSubmit(cart);
            db.SubmitChanges();

            TempData["Success"] = "Đặt hàng thành công!";
            return RedirectToAction("OrderSuccess");
        }

        public ActionResult OrderSuccess()
        {
            return View();
        }
    }
}
