using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FastFood.web.ViewModels
{
    public class UserRegisterModel
    {
        [Required]
        public string Name { get; set; } = "";
        public string City { get; set; } = "";
        public string Address { get; set; } = "";
        public string PostalCode { get; set; } = "";

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(100,ErrorMessage ="the {0} must be atleast 1 charector long", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name="Password")]
        public string Password { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password Did't Match")]
        public string ConfPassword { get; set; } = "";


        public IEnumerable<SelectListItem>? roleList { get; set; }

        public string RoleSelected { get; set; } = "";
    }
}
