namespace ECommerce.Models;

public partial class TbProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public virtual TbProduct Product { get; set; } = null!;
}
