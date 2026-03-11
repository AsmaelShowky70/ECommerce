namespace ECommerce.Models;

public class TbOrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }

    public TbOrder Order { get; set; } = null!;
    public TbProduct Product { get; set; } = null!;
}
