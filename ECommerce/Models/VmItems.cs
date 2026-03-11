namespace ECommerce.Models
{
    public class VmItems
    {
        public VmItems()
        {
            Categories = new List<TbCategory>();
            Products = new List<TbProduct>();
            Reviews = new List<TbReview>();
        }
        public List <TbCategory> Categories { get; set; }
        public List <TbProduct> Products { get; set; }
        public List <TbReview> Reviews { get; set; }
    }
}
