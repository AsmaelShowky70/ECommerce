using System;
using System.Collections.Generic;

namespace ECommerce.Models;

public partial class TbProduct
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public string Photo { get; set; } = null!;

    public int CatId { get; set; }

    public virtual TbCategory Cat { get; set; } = null!;

    public virtual ICollection<TbCart> TbCarts { get; set; } = new List<TbCart>();

    public virtual ICollection<TbProductImage> TbProductImages { get; set; } = new List<TbProductImage>();

    public virtual ICollection<TbOrderItem> TbOrderItems { get; set; } = new List<TbOrderItem>();
}
