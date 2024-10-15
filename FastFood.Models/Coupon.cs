using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.Models
{
    public class Coupon
    {
        [Key]
        public int Id {  get; set; }
        [Required]
        public string Title { get; set; }
        public string Type { get; set; }
        public double Discount {  get; set; }
        public double MinimumAmount {  get; set; }
        public byte[] CoupanPicture { get; set; }
        public bool IsActive { get; set; }
    }
    public enum CoupanType
    {
        percent=0,
        Currency=1
    }
}
