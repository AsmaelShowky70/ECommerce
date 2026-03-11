namespace ECommerce.Models;

public class VmProductDetails
{
    public TbProduct Product { get; set; } = null!;

    public List<string> Images { get; set; } = new();
}
