using System.Net;
using System.Net.Mail;
using System.Text;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReviewsController : Controller
{
    private readonly SooqcomContext db = new();
    private readonly IConfiguration config;
    private readonly IWebHostEnvironment env;

    public ReviewsController(IConfiguration config, IWebHostEnvironment env)
    {
        this.config = config;
        this.env = env;
    }

    public IActionResult Index()
    {
        var messages = db.TbReviews.OrderByDescending(x => x.Id).ToList();
        return View(messages);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var review = db.TbReviews.FirstOrDefault(x => x.Id == id);
        if (review == null)
        {
            return NotFound();
        }

        var vm = new VmReviewReply
        {
            ReviewId = review.Id,
            CustomerName = review.Name ?? string.Empty,
            CustomerEmail = review.Email ?? string.Empty,
            CustomerSubject = review.Supject ?? string.Empty,
            CustomerMessage = review.Description ?? string.Empty,
            ReplySubject = $"RE: {review.Supject}",
            ReplyBody = string.Empty
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult Reply(VmReviewReply vm)
    {
        var review = db.TbReviews.FirstOrDefault(x => x.Id == vm.ReviewId);
        if (review == null)
        {
            return RedirectToAction(nameof(Index));
        }

        vm.CustomerName = review.Name ?? string.Empty;
        vm.CustomerEmail = review.Email ?? string.Empty;
        vm.CustomerSubject = review.Supject ?? string.Empty;
        vm.CustomerMessage = review.Description ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View("Details", vm);
        }

        var (sent, errorMessage) = TrySendEmail(vm.CustomerEmail, vm.ReplySubject, vm.ReplyBody);
        if (sent)
        {
            TempData["Success"] = "Reply sent successfully.";
            return RedirectToAction(nameof(Details), new { id = vm.ReviewId });
        }

        var fallbackEnabled = bool.TryParse(config["EmailSettings:UseFileEmailFallback"], out var allowFallback) && allowFallback;
        if (fallbackEnabled)
        {
            var filePath = SaveReplyToOutbox(vm.CustomerEmail, vm.ReplySubject, vm.ReplyBody);
            TempData["Success"] = $"SMTP failed, but reply was saved to local outbox: {filePath}";
            return RedirectToAction(nameof(Details), new { id = vm.ReviewId });
        }

        ModelState.AddModelError(string.Empty, $"Email send failed: {errorMessage}");
        return View("Details", vm);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var message = db.TbReviews.FirstOrDefault(x => x.Id == id);
        if (message != null)
        {
            db.TbReviews.Remove(message);
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    private (bool success, string errorMessage) TrySendEmail(string toEmail, string subject, string body)
    {
        try
        {
            var host = config["EmailSettings:Host"];
            var portText = config["EmailSettings:Port"];
            var enableSslText = config["EmailSettings:EnableSsl"];
            var senderEmail = config["EmailSettings:SenderEmail"];
            var senderPassword = config["EmailSettings:SenderPassword"];
            var senderName = config["EmailSettings:SenderName"];
            var smtpUserName = config["EmailSettings:UserName"];

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(portText) || string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword))
            {
                return (false, "Missing EmailSettings in appsettings.json.");
            }

            if (!int.TryParse(portText, out var port))
            {
                return (false, "EmailSettings:Port is invalid.");
            }

            var enableSsl = bool.TryParse(enableSslText, out var parsedSsl) && parsedSsl;
            var authUser = string.IsNullOrWhiteSpace(smtpUserName) ? senderEmail : smtpUserName;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

            using var client = new SmtpClient(host, port)
            {
                DeliveryMethod = SmtpDeliveryMethod.Network,
                EnableSsl = enableSsl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(authUser, senderPassword),
                Timeout = 30000
            };

            using var mail = new MailMessage
            {
                From = string.IsNullOrWhiteSpace(senderName)
                    ? new MailAddress(senderEmail)
                    : new MailAddress(senderEmail, senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            mail.To.Add(toEmail);
            client.Send(mail);
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    private string SaveReplyToOutbox(string toEmail, string subject, string body)
    {
        var outboxFolder = Path.Combine(env.ContentRootPath, "OutboxEmails");
        Directory.CreateDirectory(outboxFolder);

        var fileName = $"reply_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.txt";
        var fullPath = Path.Combine(outboxFolder, fileName);

        var content = new StringBuilder()
            .AppendLine($"To: {toEmail}")
            .AppendLine($"Subject: {subject}")
            .AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            .AppendLine("----------------------------------------")
            .AppendLine(body)
            .ToString();

        System.IO.File.WriteAllText(fullPath, content, Encoding.UTF8);
        return fullPath;
    }
}
