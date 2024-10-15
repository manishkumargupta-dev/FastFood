using System.ComponentModel.DataAnnotations;

namespace FastFood.web.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(100, ErrorMessage = "the {0} must be atleast 1 charector long", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = "";


        [Display(Name = "Remeber me ?")]
        public bool RememberMe { get; set; }
    }
}
