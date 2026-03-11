using Microsoft.AspNetCore.Http;

namespace ECommerce.Models;

public class VmAdminProductForm
{
    public TbProduct Product { get; set; } = new();
    public List<TbCategory> Categories { get; set; } = new();
    public string? ImageLinks { get; set; }
    public List<IFormFile>? ImageFiles { get; set; }
    public IFormFile? MainImageFile { get; set; }
}
