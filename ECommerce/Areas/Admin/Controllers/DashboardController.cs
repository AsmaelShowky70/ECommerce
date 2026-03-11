using System.Text.Json;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly SooqcomContext db = new();

    public IActionResult Index()
    {
        var model = new VmAdminDashboard
        {
            UsersCount = db.TbUsers.Count(),
            ProductsCount = db.TbProducts.Count(),
            CategoriesCount = db.TbCategories.Count(),
            OrdersTotal = db.TbOrders.Count(),
            OrdersDelivered = db.TbOrders.Count(x => x.Status == "Delivered"),
            OrdersInTransit = db.TbOrders.Count(x => x.Status == "In Transit")
        };

        var months = Enumerable.Range(1, 6)
            .Select(x => DateTime.Now.AddMonths(-(6 - x)).ToString("MMM"))
            .ToList();

        var monthlySales = Enumerable.Range(1, 6)
            .Select(x => DateTime.Now.AddMonths(-(6 - x)))
            .Select(m => db.TbOrders
                .Where(o => o.OrderDate.Year == m.Year && o.OrderDate.Month == m.Month)
                .Sum(o => o.TotalAmount))
            .ToList();

        var categories = db.TbCategories.ToList();
        var categoryNames = categories.Select(c => c.Name).ToList();
        var categoryProducts = categories
            .Select(c => db.TbProducts.Count(p => p.CatId == c.Id))
            .ToList();

        ViewBag.MonthLabels = JsonSerializer.Serialize(months);
        ViewBag.MonthlySales = JsonSerializer.Serialize(monthlySales);
        ViewBag.OrderStatuses = JsonSerializer.Serialize(new[] { model.OrdersDelivered, model.OrdersInTransit, Math.Max(0, model.OrdersTotal - model.OrdersDelivered - model.OrdersInTransit) });
        ViewBag.CategoryNames = JsonSerializer.Serialize(categoryNames);
        ViewBag.CategoryProducts = JsonSerializer.Serialize(categoryProducts);

        return View(model);
    }
}
