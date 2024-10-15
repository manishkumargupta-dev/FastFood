using System.ComponentModel.DataAnnotations;

namespace FastFood.web.ViewModels
{
    public class CouponViewModel
    {
        [Required]
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Type { get; set; } = "";
        public double Discount { get; set; }
        public double MinimumAmount { get; set; }
        public byte[]? CoupanPicture { get; set; }
        public bool IsActive { get; set; }
    }
    public enum CoupanType
    {
        percent = 0,
        Currency = 1
    }
}
