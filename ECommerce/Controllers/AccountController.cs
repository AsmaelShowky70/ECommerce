using System.Security.Claims;
using ECommerce.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers;

public class AccountController : Controller
{
    private readonly SooqcomContext db = new();

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(VmLogin model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var passwordHash = DbInitializer.HashPassword(model.Password);
        var user = db.TbUsers.FirstOrDefault(x => x.Email == model.Email && x.PasswordHash == passwordHash);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return user.IsAdmin ? Redirect("/admin") : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(VmRegister model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (db.TbUsers.Any(x => x.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Email is already in use.");
            return View(model);
        }

        db.TbUsers.Add(new TbUser
        {
            FullName = model.FullName,
            Email = model.Email,
            PasswordHash = DbInitializer.HashPassword(model.Password),
            IsAdmin = false
        });
        db.SaveChanges();

        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
