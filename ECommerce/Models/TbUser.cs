namespace ECommerce.Models;

public class TbUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool IsAdmin { get; set; }

    public ICollection<TbOrder> TbOrders { get; set; } = new List<TbOrder>();
}
