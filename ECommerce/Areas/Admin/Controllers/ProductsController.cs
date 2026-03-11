using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly SooqcomContext db = new();
    private readonly IWebHostEnvironment env;

    public ProductsController(IWebHostEnvironment env)
    {
        this.env = env;
    }

    public IActionResult Index()
    {
        var products = db.TbProducts.Include(x => x.Cat).ToList();
        return View(products);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new VmAdminProductForm
        {
            Categories = db.TbCategories.ToList()
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult Create(VmAdminProductForm vm)
    {
        vm.Categories = db.TbCategories.ToList();
        NormalizeProductValidation(vm);

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if (vm.MainImageFile != null && vm.MainImageFile.Length > 0)
        {
            vm.Product.Photo = SaveMainProductImage(vm.MainImageFile);
        }

        db.TbProducts.Add(vm.Product);
        db.SaveChanges();
        SaveProductImages(vm.Product.Id, vm.ImageLinks, vm.ImageFiles, vm.Product.Photo);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = db.TbProducts.FirstOrDefault(x => x.Id == id);
        if (product == null) return NotFound();

        var vm = new VmAdminProductForm
        {
            Product = product,
            Categories = db.TbCategories.ToList()
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult Edit(VmAdminProductForm vm)
    {
        vm.Categories = db.TbCategories.ToList();
        NormalizeProductValidation(vm);

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if (vm.MainImageFile != null && vm.MainImageFile.Length > 0)
        {
            vm.Product.Photo = SaveMainProductImage(vm.MainImageFile);
        }

        db.TbProducts.Update(vm.Product);
        db.SaveChanges();
        SaveProductImages(vm.Product.Id, vm.ImageLinks, vm.ImageFiles, vm.Product.Photo);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var product = db.TbProducts.FirstOrDefault(x => x.Id == id);
        if (product == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (db.TbOrderItems.Any(x => x.ProductId == id))
        {
            TempData["Error"] = "Cannot delete product because it exists in orders.";
            return RedirectToAction(nameof(Index));
        }

        var images = db.TbProductImages.Where(x => x.ProductId == id).ToList();
        var carts = db.TbCarts.Where(x => x.ProductId == id).ToList();

        db.TbProductImages.RemoveRange(images);
        db.TbCarts.RemoveRange(carts);
        db.TbProducts.Remove(product);
        db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    private void NormalizeProductValidation(VmAdminProductForm vm)
    {
        ModelState.Remove("Product.Cat");
        ModelState.Remove("Product.TbCarts");
        ModelState.Remove("Product.TbProductImages");
        ModelState.Remove("Product.TbOrderItems");

        if (vm.MainImageFile != null && vm.MainImageFile.Length > 0)
        {
            ModelState.Remove("Product.Photo");
        }
    }

    private string SaveMainProductImage(IFormFile file)
    {
        var folder = Path.Combine(env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(folder, fileName);
        using var stream = new FileStream(fullPath, FileMode.Create);
        file.CopyTo(stream);

        return $"/uploads/products/{fileName}";
    }

    private void SaveProductImages(int productId, string? imageLinks, List<IFormFile>? files, string mainPhoto)
    {
        var links = (imageLinks ?? string.Empty)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        foreach (var link in links)
        {
            db.TbProductImages.Add(new TbProductImage { ProductId = productId, ImageUrl = link });
        }

        if (files != null && files.Any())
        {
            var folder = Path.Combine(env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(folder);

            foreach (var file in files.Where(x => x.Length > 0))
            {
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var fullPath = Path.Combine(folder, fileName);
                using var stream = new FileStream(fullPath, FileMode.Create);
                file.CopyTo(stream);

                var relativePath = $"/uploads/products/{fileName}";
                db.TbProductImages.Add(new TbProductImage { ProductId = productId, ImageUrl = relativePath });
            }
        }

        if (!db.TbProductImages.Any(x => x.ProductId == productId) && !string.IsNullOrWhiteSpace(mainPhoto))
        {
            db.TbProductImages.Add(new TbProductImage { ProductId = productId, ImageUrl = mainPhoto });
        }

        db.SaveChanges();
    }
}
