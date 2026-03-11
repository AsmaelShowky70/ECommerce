namespace ECommerce.Models;

public class VmAdminDashboard
{
    public int UsersCount { get; set; }
    public int ProductsCount { get; set; }
    public int CategoriesCount { get; set; }
    public int OrdersTotal { get; set; }
    public int OrdersDelivered { get; set; }
    public int OrdersInTransit { get; set; }
}
