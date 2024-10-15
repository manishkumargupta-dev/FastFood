using FastFood.Models;
using FastFood.Repository;
using FastFood.web.Models;
using FastFood.web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace FastFood.web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CategoriesController(ApplicationDbContext db)
        {
            _db=db;
        }
        [HttpGet]
        public IActionResult Index()
        {
            List< CategoryViewModel> data =  (from i in _db.Category
                              select new CategoryViewModel
                              {
                                  Id = i.Id,
                                  Title=i.Title,
                              }).ToList();
            
            return View(data.ToArray());
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> Create(CategoryViewModel cvm)
        {
            if(cvm is null)
            {
                return NotFound();
            }
            if (await _db.Category.AnyAsync(t=>t.Title==cvm.Title))
            {
                TempData[OperationResult.Error] = $"\"{cvm.Title}\"is already exists. Use a different Category Name.";
                return View("Create");
            }

            await _db.Category.AddAsync(new Category{Title = cvm.Title});

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var Eview =await (from i in _db.Category
                               where i.Id == id
                               select new CategoryViewModel 
                               { 
                                Id=i.Id,
                                Title=i.Title,
                               }).FirstOrDefaultAsync();
            if (id <= 0 || Eview == null)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }

            return View(Eview);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(CategoryViewModel cvm)
        {
            if (cvm == null)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            var uCat = await _db.Category.FindAsync(cvm.Id);

            if (cvm.Id <= 0 || uCat == null)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            //same title
            if (cvm.Title == uCat.Title)
            {
                TempData[OperationResult.Error] = $"\"{cvm.Title}\"is the same. Use a different Category Name.";
                return RedirectToAction("Edit", new { cvm.Id });
            }//All title match
            if (await _db.Category.AnyAsync(t => t.Title == cvm.Title))
            {
                TempData[OperationResult.Error] = $"\"{cvm.Title}\"is already exists. Use a different Category Name.";
                return View("Create");
            }
            
            uCat.Title=cvm.Title;
            
                await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var Dview = await (from i in _db.Category
                               where i.Id == id
                               select new CategoryViewModel
                               {
                                   Id=i.Id,
                                   Title=i.Title
                               }).FirstOrDefaultAsync();
            if (Dview == null || id<=0) {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            };
            return View(Dview);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(CategoryViewModel cvm)
        {
            var DCat = await _db.Category.FindAsync(cvm.Id);
            if (DCat == null || cvm.Id <= 0)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
                _db.Category.Remove(DCat);

            await _db.SaveChangesAsync();

            TempData[OperationResult.Sucess] = "Data deleted sucessfuly";
            return RedirectToAction("Index");
        }


        //public IActionResult CheckTitleExiet(CategoryViewModel cvm)
        //{
        //    bool isbool = (from i in _db.Category
        //                   where i.Title == cvm.Title
        //                   select true).Any();
        //    if (isbool)
        //    {
        //        TempData[OperationResult.Error] = $"\"{cvm.Title}\" is Allredy Exites";
        //        return RedirectToAction("Edit",new {cvm.Id});
        //    }
        //    return View();
        //}

    }
}
