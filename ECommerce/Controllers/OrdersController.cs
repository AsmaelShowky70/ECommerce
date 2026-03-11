using System.Security.Claims;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly SooqcomContext db = new();

    public IActionResult MyOrders()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var orders = db.TbOrders
            .Include(x => x.TbOrderItems)
            .ThenInclude(x => x.Product)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.OrderDate)
            .ToList();

        return View(orders);
    }
}
