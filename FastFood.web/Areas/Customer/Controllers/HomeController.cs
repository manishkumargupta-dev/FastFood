using FastFood.Repository;
using FastFood.web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastFood.web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext _context)
        {
            this._context = _context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new ItemListViewModel()
            {
                Items = await _context.Item.Include(x => x.Category).Include(y => y.Subcategory).ToListAsync(),
                Categories = await _context.Category.ToListAsync(),
                Coupons = await _context.Coupon.Where(x => x.IsActive == true).ToListAsync(),
            };
            return View(vm);
        }
    }
}
