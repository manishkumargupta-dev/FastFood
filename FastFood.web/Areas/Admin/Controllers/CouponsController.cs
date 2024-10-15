using FastFood.Models;
using FastFood.Repository;
using FastFood.web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using FastFood.web.Models;
namespace FastFood.web.Areas.Admin.Controllers
{
    [Area("Admin")]
   public class CouponsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CouponsController(ApplicationDbContext _db)
        {
            this._db = _db;
        }
        //public byte[] GetImage(int id)
        //{
        //    var img = from i in _db.Coupon
        //              where i.Id == id
        //              select i.CoupanPicture.FirstOrDefault();
        //    return img.ToArray();
        //}
        [HttpGet]
        public IActionResult Index()
        {
            var item = _db.Coupon.ToList();
            return View(item);
        }
        [HttpGet]
        public IActionResult Create()=>View();
        [HttpPost]
        public async Task<IActionResult> Create(CouponViewModel CVM)
        {
            if (!ModelState.IsValid)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            var CoupanExists = await _db.Coupon.FirstOrDefaultAsync(x =>
            x.Title.Trim().ToLower() == CVM.Title.Trim().ToLower()
            && x.Discount == CVM.Discount
            && x.MinimumAmount==CVM.MinimumAmount);
            if (CoupanExists!=null)
            {
                TempData[OperationResult.Error] = "Coupan alredy Exists";
                return RedirectToAction("Index");
            }
            var files = Request.Form.Files;
            using (var fileSream = files[0].OpenReadStream())
            {
                using(MemoryStream ms=new MemoryStream())
                {
                    fileSream.CopyTo(ms);
                    CVM.CoupanPicture = ms.ToArray();
                }
            }
            Coupon c = new Coupon
            {
                Id=CVM.Id,
                Title=CVM.Title,
                Type=CVM.Type,
                Discount=CVM.Discount,
                MinimumAmount=CVM.MinimumAmount,
                CoupanPicture=CVM.CoupanPicture,
                IsActive=CVM.IsActive
            };
            
            await _db.Coupon.AddAsync(c);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var item = _db.Coupon.FirstOrDefault(x => x.Id == id);
            if (item == null)
            {
                TempData[OperationResult.Error] = "Coupan not found";
            }
            var couponViewModel = new CouponViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Type = item.Type,
                Discount = item.Discount,
                CoupanPicture = item.CoupanPicture,
                IsActive = item.IsActive,
                MinimumAmount = item.MinimumAmount,

            };
            return View(couponViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(CouponViewModel CVM)
        {
            var coupan = _db.Coupon.FirstOrDefault(x => x.Id == CVM.Id);
                if (coupan == null)
                {
                TempData[OperationResult.Error] = "coupan not found";
                }
            var CoupanExists = await _db.Coupon.FirstOrDefaultAsync(x =>
                x.Title.Trim().ToLower() == CVM.Title.Trim().ToLower()
                && x.Discount == CVM.Discount
                && x.MinimumAmount == CVM.MinimumAmount);
            if (CoupanExists != null)
            {
                TempData[OperationResult.Error] = "Coupan alredy Exists";
                return RedirectToAction("Index");
            }
            if (ModelState.IsValid)
            {
                var files = Request.Form.Files;
                if (files.Count > 0)
                {
                    using (var fileStream = files[0].OpenReadStream())
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fileStream.CopyTo(ms);
                            coupan.CoupanPicture = ms.ToArray();
                        }
                    }
                }
            coupan.Id = CVM.Id;
            coupan.Title = CVM.Title;
            coupan.Type = CVM.Type;
            coupan.Discount = CVM.Discount;
            coupan.MinimumAmount = CVM.MinimumAmount;
            coupan.IsActive = CVM.IsActive;
            }
           

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var item = _db.Coupon.FirstOrDefault(x => x.Id == id);
            if (item==null)
            {
                return NotFound();
            }
            var couponViewModel = new CouponViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Type = item.Type,
                Discount = item.Discount,
                CoupanPicture = item.CoupanPicture,
                IsActive = item.IsActive,
                MinimumAmount = item.MinimumAmount,

            };
            return View(couponViewModel);
        }
        [HttpPost]
        public IActionResult Delete(CouponViewModel cvm) {
            if (cvm == null)
            {
                TempData[OperationResult.Error] = "coupan not found";
                return RedirectToAction("Index");
            }
            var item=_db.Coupon.FirstOrDefault(x=>x.Id==cvm.Id);
            if(item == null) 
            {
                TempData[OperationResult.Error] = "coupan not found";
                return RedirectToAction("Index");
            }
            
            _db.Coupon.Remove(item);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
