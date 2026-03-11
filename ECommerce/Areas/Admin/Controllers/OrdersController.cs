using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly SooqcomContext db = new();

    public IActionResult Index()
    {
        var orders = db.TbOrders
            .Include(x => x.User)
            .OrderByDescending(x => x.OrderDate)
            .ToList();

        return View(orders);
    }

    [HttpPost]
    public IActionResult UpdateStatus(int id, string status)
    {
        var order = db.TbOrders.FirstOrDefault(x => x.Id == id);
        if (order != null)
        {
            order.Status = status;
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}
