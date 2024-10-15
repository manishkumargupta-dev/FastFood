using FastFood.web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.web.Areas.Identity.Controllers
{
    public class AccountController : Controller
    {
        [Area("Identity")]
        public IActionResult Index()
        {
            return Register();
        }
        public IActionResult Register()
        {
            
            return View();
        }
    }
}
