using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly SooqcomContext db = new();
    private readonly IWebHostEnvironment env;

    public CategoriesController(IWebHostEnvironment env)
    {
        this.env = env;
    }

    public IActionResult Index()
    {
        return View(db.TbCategories.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TbCategory());
    }

    [HttpPost]
    public IActionResult Create(TbCategory model, IFormFile? photoFile)
    {
        ModelState.Remove(nameof(TbCategory.TbProducts));
        if (photoFile != null && photoFile.Length > 0)
        {
            ModelState.Remove(nameof(TbCategory.Photo));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (photoFile != null && photoFile.Length > 0)
        {
            model.Photo = SaveCategoryImage(photoFile);
        }

        db.TbCategories.Add(model);
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = db.TbCategories.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    public IActionResult Edit(TbCategory model, IFormFile? photoFile)
    {
        ModelState.Remove(nameof(TbCategory.TbProducts));
        if (photoFile != null && photoFile.Length > 0)
        {
            ModelState.Remove(nameof(TbCategory.Photo));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = db.TbCategories.FirstOrDefault(x => x.Id == model.Id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = model.Name;
        existing.Description = model.Description;
        existing.Photo = model.Photo;

        if (photoFile != null && photoFile.Length > 0)
        {
            existing.Photo = SaveCategoryImage(photoFile);
        }

        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var item = db.TbCategories.FirstOrDefault(x => x.Id == id);
        if (item == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (db.TbProducts.Any(x => x.CatId == id))
        {
            TempData["Error"] = "Cannot delete category while it has products.";
            return RedirectToAction(nameof(Index));
        }

        db.TbCategories.Remove(item);
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private string SaveCategoryImage(IFormFile file)
    {
        var folder = Path.Combine(env.WebRootPath, "uploads", "categories");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(folder, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        file.CopyTo(stream);

        return $"/uploads/categories/{fileName}";
    }
}
