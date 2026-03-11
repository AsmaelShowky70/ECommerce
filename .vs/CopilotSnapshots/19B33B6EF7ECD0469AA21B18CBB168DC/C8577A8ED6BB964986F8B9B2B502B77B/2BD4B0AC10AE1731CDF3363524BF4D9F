using System.Security.Claims;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly SooqcomContext db = new SooqcomContext();

        public IActionResult Index()
        {
            var userId = GetCurrentUserId();
            var items = db.TbCarts
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .ToList();

            return View(items);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var userId = GetCurrentUserId();
            var items = db.TbCarts
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .ToList();

            if (!items.Any())
            {
                return RedirectToAction("Index");
            }

            return View(items);
        }

        [HttpPost]
        public IActionResult Checkout(string paymentMethod, string cardName, string cardNumber, string expiryDate, string cvv, string paypalEmail)
        {
            var userId = GetCurrentUserId();
            var items = db.TbCarts
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .ToList();

            if (!items.Any())
            {
                return RedirectToAction("Index");
            }

            if (paymentMethod == "visa")
            {
                if (string.IsNullOrWhiteSpace(cardName) || string.IsNullOrWhiteSpace(cardNumber) || string.IsNullOrWhiteSpace(expiryDate) || string.IsNullOrWhiteSpace(cvv))
                {
                    TempData["CheckoutError"] = "Please complete all Visa card fields.";
                    return RedirectToAction("Checkout");
                }
            }
            else if (paymentMethod == "paypal")
            {
                if (string.IsNullOrWhiteSpace(paypalEmail))
                {
                    TempData["CheckoutError"] = "Please enter your PayPal email.";
                    return RedirectToAction("Checkout");
                }
            }
            else
            {
                TempData["CheckoutError"] = "Please select a payment method.";
                return RedirectToAction("Checkout");
            }

            var order = new TbOrder
            {
                UserId = int.Parse(userId),
                OrderDate = DateTime.Now,
                Status = "In Transit",
                TotalAmount = items.Sum(x => x.Product.Price * x.Qty)
            };

            db.TbOrders.Add(order);
            db.SaveChanges();

            var orderItems = items.Select(x => new TbOrderItem
            {
                OrderId = order.Id,
                ProductId = x.ProductId,
                Qty = x.Qty,
                UnitPrice = x.Product.Price
            }).ToList();

            db.TbOrderItems.AddRange(orderItems);
            db.TbCarts.RemoveRange(items);
            db.SaveChanges();

            TempData["CheckoutSuccess"] = "Payment completed successfully. Your order is now in transit.";
            return RedirectToAction("MyOrders", "Orders");
        }

        [HttpPost]
        public IActionResult Add(int productId)
        {
            var userId = GetCurrentUserId();
            var product = db.TbProducts.FirstOrDefault(x => x.Id == productId);
            if (product == null)
            {
                return NotFound();
            }

            var existingItem = db.TbCarts.FirstOrDefault(x => x.UserId == userId && x.ProductId == productId);
            if (existingItem == null)
            {
                db.TbCarts.Add(new TbCart
                {
                    UserId = userId,
                    ProductId = productId,
                    Qty = 1
                });
            }
            else
            {
                existingItem.Qty += 1;
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int qty)
        {
            var userId = GetCurrentUserId();
            var item = db.TbCarts.FirstOrDefault(x => x.Id == id && x.UserId == userId);
            if (item == null)
            {
                return RedirectToAction("Index");
            }

            item.Qty = qty < 1 ? 1 : qty;
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var userId = GetCurrentUserId();
            var item = db.TbCarts.FirstOrDefault(x => x.Id == id && x.UserId == userId);
            if (item != null)
            {
                db.TbCarts.Remove(item);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}
