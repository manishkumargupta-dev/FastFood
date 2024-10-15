using FastFood.Models;
using FastFood.Repository;
using FastFood.web.Models;
using FastFood.web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace FastFood.web.Areas.Admin.Controllers
{
        [Area("Admin")]
    public class SubCategoriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SubCategoriesController(ApplicationDbContext _db)
        {
                this._db = _db;
        }
        public async Task<IActionResult> Index()
        {
            var Sub=await (from i in _db.Subcategory
                           join s in _db.Category on i.CategoryID equals s.Id
                            select new SubcategoryViewModel
                            {
                                Id=i.Id,
                                Title=i.Title,
                                CategoryID=i.CategoryID,
                                Category= new CategoryViewModel { Id=s.Id,Title=s.Title}
                            }).ToListAsync();
            return View(Sub);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.category = new SelectList(await _db.Category.ToListAsync(), "Id", "Title");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(SubcategoryViewModel SubCat)
        {
           
            
            if (!ModelState.IsValid) RedirectToAction("Create");

            var a = await (from i in _db.Subcategory
                           where i.Title == SubCat.Title && i.CategoryID == SubCat.CategoryID
                           select i).FirstOrDefaultAsync();
            if (a != null ? true : false)
            {
                TempData[OperationResult.Error] = "Subcategory Allredy exists.Please Enter diffrent SubCategory or title";
                return RedirectToAction("Create", new { ViewBag.category });
            }

            Subcategory sub = new Subcategory() { 
                Title = SubCat.Title,
                CategoryID = SubCat.CategoryID
            };

            await _db.Subcategory.AddAsync(sub);
                _db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var subCat= await _db.Subcategory.FirstOrDefaultAsync(x=>x.Id==id);
            if (id <= 0 || subCat == null)
            {
                TempData[OperationResult.Error] = "Data not found";

                return RedirectToAction("Index");
            }

            SubcategoryViewModel scat = new SubcategoryViewModel
            {
                Id = subCat.Id,
                Title = subCat.Title,
                CategoryID = subCat.CategoryID,

            };
            ViewBag.category = new SelectList(await _db.Category.ToListAsync(), "Id", "Title", scat.CategoryID);
            return View(scat);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(SubcategoryViewModel SubCat)
        {
            var sub = await _db.Subcategory.FirstOrDefaultAsync(x=>x.Id==SubCat.Id);

            if(sub==null || SubCat == null) 
            {
                TempData[OperationResult.Error] = "Data not found.plz.. try again";
                return RedirectToAction("Index");
            }

            var a = await (from i in _db.Subcategory
                           where i.Title == SubCat.Title 
                           && i.CategoryID == SubCat.CategoryID
                           select i).FirstOrDefaultAsync();
            if (a != null ? true : false)
            {
                TempData[OperationResult.Error] = "Subcategory alredy exists in same category";
                return RedirectToAction("Edit",new {SubCat.Id});
            }
            
            sub.Title = SubCat.Title;
            sub.CategoryID=SubCat.CategoryID;

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {

            var Dview = await (from i in _db.Subcategory
                               join s in _db.Category on i.CategoryID equals s.Id
                               where i.Id == id
                               select new SubcategoryViewModel
                               {
                                   Id = i.Id,
                                   Title = i.Title,
                                   Category=new CategoryViewModel() { Id=s.Id,Title=s.Title}
                               }).FirstOrDefaultAsync();
            if (Dview == null||id <= 0)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            return View(Dview); ;
        }
        [HttpPost]
        public async Task<IActionResult> Delete(SubcategoryViewModel cvm)
        {
            var DCat = await _db.Subcategory.FirstOrDefaultAsync(x=>x.Id==cvm.Id);
            if (DCat == null || cvm.Id <= 0)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            
            _db.Subcategory.Remove(DCat);

            await _db.SaveChangesAsync();

            TempData[OperationResult.Sucess] = "Data deleted sucessfuly";
            return RedirectToAction("Index");
        }
    }
}
