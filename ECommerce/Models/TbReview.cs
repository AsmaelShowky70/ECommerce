using System;
using System.Collections.Generic;

namespace ECommerce.Models;

public partial class TbReview
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Supject { get; set; }

    public string? Description { get; set; }
}
