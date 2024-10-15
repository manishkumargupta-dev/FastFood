using System.ComponentModel.DataAnnotations;

namespace FastFood.web.ViewModels
{
    public class CategoryViewModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = "";
    }
}
