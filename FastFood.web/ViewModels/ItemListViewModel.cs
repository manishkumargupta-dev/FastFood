using FastFood.Models;

namespace FastFood.web.ViewModels
{
    public class ItemListViewModel
    {
        public List<Item>? Items { get; set; }
        public List<Category>? Categories {  get; set; }
        public List<Coupon>? Coupons { get; set; }

    }
}
