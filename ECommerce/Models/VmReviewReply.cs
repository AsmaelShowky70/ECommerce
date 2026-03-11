using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models;

public class VmReviewReply
{
    public int ReviewId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string CustomerSubject { get; set; } = string.Empty;

    public string CustomerMessage { get; set; } = string.Empty;

    [Required]
    public string ReplySubject { get; set; } = string.Empty;

    [Required]
    public string ReplyBody { get; set; } = string.Empty;
}
