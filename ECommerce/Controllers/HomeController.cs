using ECommerce.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    public class HomeController : Controller
    {
        SooqcomContext db = new SooqcomContext();

        public IActionResult Index()
        {
            VmItems vm = new VmItems();

            vm.Categories = db.TbCategories.ToList();
            vm.Products = db.TbProducts.ToList();
            return View(vm);
        }

        public IActionResult Category()
        {
            var categories = db.TbCategories.ToList();
            return View(categories);
        }

        public IActionResult Products(int id)
        {
            var products = db.TbProducts.Where(x => x.CatId == id).ToList();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = db.TbProducts
                .Include(x => x.Cat)
                .FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            EnsureProductImagesSupport(product.Id, product.Photo);

            var images = db.TbProductImages
                .Where(x => x.ProductId == product.Id)
                .OrderBy(x => x.Id)
                .Select(x => x.ImageUrl)
                .ToList();

            var vm = new VmProductDetails
            {
                Product = product,
                Images = images
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult ProductSearch(string xname)
        {
            if (string.IsNullOrWhiteSpace(xname))
            {
                var allProducts = db.TbProducts.ToList();
                return View(allProducts);
            }

            var products = db.TbProducts.Where(x => x.Name.Contains(xname)).ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(string Name, string Email, string Supject, string Description)
        {
            if (!string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Email))
            {
                db.TbReviews.Add(new TbReview { Name = Name, Email = Email, Supject = Supject, Description = Description });
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private void EnsureProductImagesSupport(int productId, string fallbackPhoto)
        {
            db.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'[dbo].[TbProductImage]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TbProductImage](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ProductId] INT NOT NULL,
        [ImageUrl] NVARCHAR(500) NOT NULL,
        CONSTRAINT [FK_TbProductImage_TbProduct] FOREIGN KEY([ProductId]) REFERENCES [dbo].[TbProduct]([Id])
    );
END");

            var hasImages = db.TbProductImages.Any(x => x.ProductId == productId);
            if (hasImages)
            {
                return;
            }

            db.TbProductImages.AddRange(
                new TbProductImage { ProductId = productId, ImageUrl = fallbackPhoto },
                new TbProductImage { ProductId = productId, ImageUrl = $"https://picsum.photos/seed/product-{productId}-1/900/700" },
                new TbProductImage { ProductId = productId, ImageUrl = $"https://picsum.photos/seed/product-{productId}-2/900/700" }
            );

            db.SaveChanges();
        }
    }
}
