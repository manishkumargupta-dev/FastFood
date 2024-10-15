using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.Models
{
    public class Subcategory
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        //Category frogine
        public int CategoryID { get; set; }
        public virtual Category Category { get; set; }
    }
}
