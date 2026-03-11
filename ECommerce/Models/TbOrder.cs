namespace ECommerce.Models;

public class TbOrder
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";

    public TbUser User { get; set; } = null!;
    public ICollection<TbOrderItem> TbOrderItems { get; set; } = new List<TbOrderItem>();
}
