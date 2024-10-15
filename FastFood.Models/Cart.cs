using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }
        public int ItemId {  get; set; }
        //Item foreign
        public virtual ICollection<Item> Item { get; set; }
        public string ApplicationUserId {  get; set; }
        //Application user
        public virtual ApplicationUser ApplicationUser { get; set; }
        [Required,MinLength(1)]
        int Count { get; set; }
    }
}
