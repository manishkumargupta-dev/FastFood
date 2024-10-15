using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.Models
{
    public class Item
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public double Price { get; set; }
        //category foreign
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        //subcategory foreign
        public int SubCategoryId {  get; set; }
        public virtual ICollection<Subcategory> Subcategory { get; set; }
    }
}
