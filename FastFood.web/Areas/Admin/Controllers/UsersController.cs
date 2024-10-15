using FastFood.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FastFood.web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _db;
        public UsersController(ApplicationDbContext db)
        {
            this._db = db;
        }
        public IActionResult Index()
        {
            var claimsIdenetity = (ClaimsIdentity)this.User.Identity;
            var claim=claimsIdenetity.FindFirst(ClaimTypes.NameIdentifier);
            return View(_db.ApplicationUser.Where(x=>x.Id!=claim.Value).ToList());
        }
    }
}
