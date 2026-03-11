using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly SooqcomContext db = new();

    public IActionResult Index()
    {
        return View(db.TbUsers.OrderByDescending(x => x.Id).ToList());
    }

    [HttpPost]
    public IActionResult MakeAdmin(int id)
    {
        var user = db.TbUsers.FirstOrDefault(x => x.Id == id);
        if (user != null)
        {
            user.IsAdmin = true;
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}
