using lab9.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace lab9.Controllers
{
    public class ProductsController : Controller
    {
        // 🔹 Lista estática que simula una base de datos
        private static List<ProductModel> products = new List<ProductModel>
        {
            new ProductModel { ProductId = 1, Name = "Laptop", Category = "Tecnología", Price = 2500.00m, Stock = 10 },
            new ProductModel { ProductId = 2, Name = "Teclado", Category = "Accesorios", Price = 120.50m, Stock = 25 },
            new ProductModel { ProductId = 3, Name = "Monitor", Category = "Tecnología", Price = 899.99m, Stock = 8 }
        };

        // GET: Products
        public ActionResult Index()
        {
            return View(products);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        public ActionResult Create(ProductModel product)
        {
            try
            {
                product.ProductId = products.Max(p => p.ProductId) + 1;
                products.Add(product);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel updatedProduct)
        {
            try
            {
                var product = products.FirstOrDefault(p => p.ProductId == id);
                if (product != null)
                {
                    product.Name = updatedProduct.Name;
                    product.Category = updatedProduct.Category;
                    product.Price = updatedProduct.Price;
                    product.Stock = updatedProduct.Stock;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }



        // GET: Products/Details/5
        public ActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product != null)
            {
                products.Remove(product);
            }
            return RedirectToAction("Index");
        }

    }
}
