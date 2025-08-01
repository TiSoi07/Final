using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : BaseController

    {
        private readonly dbWebOnlineDataContext db = new dbWebOnlineDataContext();

        public ActionResult Index()
        {
            // Lấy danh mục mỹ phẩm (cosmetics) và điện tử (electronics)
            var cosmeticsCategories = db.Categories
                                        .Where(c => c.category_code.StartsWith("cosmetics"))
                                        .Take(4)
                                        .ToList();

            var electronicsCategories = db.Categories
                                          .Where(c => c.category_code.StartsWith("electronics"))
                                          .Take(4)
                                          .ToList();

            // Ghép danh mục với 5 sản phẩm đầu tiên trong mỗi danh mục
            var categoriesToDisplay = cosmeticsCategories.Concat(electronicsCategories).ToList();
            var catWithProducts = new List<Tuple<Category, List<Product>>>();

            foreach (var cat in categoriesToDisplay)
            {
                var products = db.Products
                                 .Where(p => p.category_id == cat.category_id)
                                 .OrderByDescending(p => p.product_id) // hoặc OrderByDescending(p => p.created_at) nếu có cột ngày tạo
                                 .Take(5)
                                 .ToList();

                catWithProducts.Add(Tuple.Create(cat, products));
            }

            ViewBag.CategoriesWithProducts = catWithProducts;


            // Gửi model để hiển thị sidebar (2 nhóm danh mục)
            return View(Tuple.Create(cosmeticsCategories, electronicsCategories));
        }
        public ActionResult CategoryProducts(int id)
        {
            var products = db.Products.Where(p => p.category_id == id).ToList();
            var category = db.Categories.FirstOrDefault(c => c.category_id == id);
            ViewBag.CategoryName = category?.category_name;
            return View(products);
        }

        // Chi tiết sản phẩm
        public ActionResult ProductDetail(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            var product = db.Products.FirstOrDefault(p => p.product_id == id.Value);
            if (product == null)
                return HttpNotFound();
            // ✅ Ghi log hành động
            LogEvent(
                eventType: "View",
                productId: (int?)product.product_id,               
                categoryId: (int?)product.category_id,               
                categoryCode: product.Category?.category_code,
                brand: product.brand_name,
                price: product.price
            );

            return View(product);
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var product = db.Products.FirstOrDefault(p => p.product_id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product model)
        {
            if (ModelState.IsValid)
            {
                var existingProduct = db.Products.FirstOrDefault(p => p.product_id == model.product_id);
                if (existingProduct != null)
                {
                    existingProduct.product_name = model.product_name;
                    existingProduct.price = model.price;
                    existingProduct.brand_name = model.brand_name;
                    existingProduct.category_id = model.category_id;
                    existingProduct.image_url = model.image_url;

                    db.SubmitChanges();
                }

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // Liên hệ
        public ActionResult Contact()
        {
            ViewBag.Message = "Thông tin liên hệ.";
            return View();
        }


        public ActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return View(new List<Product>());
            }

            var normalizedQuery = query.ToLower();

            var results = db.Products
                            .Where(p => p.product_name.ToLower().Contains(normalizedQuery) ||
                                        (p.product_name != null && p.product_name.ToLower().Contains(normalizedQuery)))
                            .ToList();

            ViewBag.Query = query;
            return View(results);
        }

    }
}
