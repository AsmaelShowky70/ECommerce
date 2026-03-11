using System;
using System.Collections.Generic;

namespace ECommerce.Models;

public partial class TbCart
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public int Qty { get; set; }

    public int ProductId { get; set; }

    public virtual TbProduct Product { get; set; } = null!;
}
