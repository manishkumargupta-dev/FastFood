using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.Models
{
    public class OrderDetails
    {
        [Key]
        public int Id { get; set; }
        public int OrderHeaderId { get; set; }
        //order header
        public virtual ICollection<OrderHeader> OrderHeader { get; set; }
        public int ItemId { get; set; }
        public virtual ICollection<Item> Item { get; set; }
        public int Count {  get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string price {  get; set; }
    }
}
