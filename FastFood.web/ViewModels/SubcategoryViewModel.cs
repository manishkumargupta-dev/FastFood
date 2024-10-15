namespace FastFood.web.ViewModels
{
    public class SubcategoryViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int CategoryID { get; set; }
        public CategoryViewModel? Category { get; set; }
    }
}
