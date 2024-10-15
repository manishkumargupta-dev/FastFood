using AutoMapper;
using FastFood.Models;
using FastFood.Repository;
using FastFood.web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FastFood.web.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.IO;
using System.Drawing;

namespace FastFood.web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ItemController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _environment;
        private readonly IMapper mapper;
        public ItemController(ApplicationDbContext _db, IMapper mapper, IWebHostEnvironment environment)
        {
            this._db = _db;
            this.mapper = mapper;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            //var item = _db.Item
            //   .Include(x => x.Category)
            //   .Include(y => y.Subcategory)
            //   .Select(model => new ItemViewModel()
            //   {
            //       Id = model.Id,
            //       Title = model.Title,
            //       Description = model.Description,
            //       Price = model.Price,
            //       Image = model.Image,
            //       CategoryId= model.CategoryId,
            //       Category = model.Category
            //                 .Select(c => new CategoryViewModel
            //                   {
            //                       Id = c.Id,
            //                       Title = c.Title
            //                   }).FirstOrDefault(),
            //       SubCategoryId = model.SubCategoryId,
            //       Subcategory = model.Subcategory
            //                    .Select(j => new SubcategoryViewModel
            //                    {
            //                        Id = j.Id,
            //                        Title = j.Title
            //                    }).FirstOrDefault()
            //   }).ToList();

            var items = (from i in _db.Item
                         join c in _db.Category on i.CategoryId equals c.Id into cat
                         from c in cat.DefaultIfEmpty()
                         join s in _db.Subcategory on i.SubCategoryId equals s.Id into subcat
                         from s in subcat.DefaultIfEmpty()
                         select new ItemViewModel
                         {
                             Id = i.Id,
                             Title = i.Title,
                             Description = i.Description,
                             Image = i.Image,
                             Price = i.Price,
                             Category = c != null ? new CategoryViewModel() { Id = c.Id, Title = c.Title } : null,
                             Subcategory = s != null ? new SubcategoryViewModel() { Id = s.Id, Title = s.Title } : null
                         }).ToList();

            return View(items);

        }
        [HttpGet]
        public async Task<JsonResult> GetSubCategory(int catId)
        {
            var sub = await (from i in _db.Subcategory
                             where i.CategoryID == catId
                             select new SubcategoryViewModel
                             {
                                 Id =i.Id,
                                 Title=i.Title,
                                 CategoryID=i.CategoryID
                             }).ToListAsync();
            return Json(sub);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.cat = new SelectList(await _db.Category.ToListAsync(), "Id", "Title");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ItemViewModel item)
        {
            var check = await (from it in _db.Item
                               where it.Title == item.Title
                                     && it.SubCategoryId == item.SubCategoryId
                                     && it.CategoryId == item.CategoryId
                                     && it.Price==item.Price
                               select it).FirstOrDefaultAsync();

            if (check!=null)
            {
                TempData[OperationResult.Error] = "Data alredy exist";
                return RedirectToAction("Create");
            }
            
            Item i=new Item();
            if (ModelState.IsValid)
            {
                if (item.ImageUrl!= null && item.ImageUrl.Length>0)
                {
                    var uploadurl = @"Images/Items";
                    var fileName=Guid.NewGuid().ToString()+ "-" + item.ImageUrl.FileName;
                    var path=Path.Combine(_environment.WebRootPath, uploadurl,fileName);
                    Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, uploadurl));
                    await item.ImageUrl.CopyToAsync(new FileStream(path,FileMode.Create));
                    i.Image = "~/" + uploadurl + "/" + fileName;
                    i.Id = item.Id;
                    i.Title = item.Title;
                    i.Price = item.Price;
                    i.Description = item.Description;
                    i.CategoryId = item.CategoryId;
                    i.SubCategoryId=item.SubCategoryId;
                }
                else
                {
                    TempData[OperationResult.Error] = "Image not found";
                    return View("Create", new {item});
                }
            }
            await _db.Item.AddAsync(i);

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.Item.FirstOrDefaultAsync(x=>x.Id==id);
            if(item == null||id<=0)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }

            ViewBag.cat =new SelectList(await _db.Category.ToListAsync(), "Id", "Title",item.CategoryId);
            ViewBag.subcat= new SelectList(await _db.Subcategory.ToListAsync(),"Id", "Title",item.SubCategoryId);
            ItemViewModel it = new ItemViewModel() {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Price = item.Price,
                CategoryId = item.CategoryId,
                SubCategoryId = item.SubCategoryId,
            };
            return View(it);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ItemViewModel item)
        {
            var itemscheck= await _db.Item.FirstOrDefaultAsync(i => 
                                    i.Title.Trim().ToLower() == item.Title.Trim().ToLower()
                                    && i.Price == item.Price 
                                    && i.CategoryId == item.CategoryId 
                                   && i.SubCategoryId == item.SubCategoryId 
                                   && i.Description.Trim().ToLower() == item.Description.Trim().ToLower());
            if (itemscheck != null)
            {
                TempData[OperationResult.Error] = "Data alredy exists";
                return RedirectToAction("Index");
            }
            var Uitem=await _db.Item.FirstOrDefaultAsync(x=>x.Id==item.Id);
            if (Uitem == null)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }

                if (item.ImageUrl!=null)
                {
                    if (Uitem.Image != null)
                    {
                        var reletvePath = Uitem.Image.Replace("~/",string.Empty);
                        var absulatePath = Path.Combine(_environment.WebRootPath,reletvePath);
                        //file exists
                        if (System.IO.File.Exists(absulatePath))
                        {
                        //Image delete
                            await Task.Run(() => System.IO.File.Delete(absulatePath));
                        }
                    }
                    var uploadlocation = @"Images/Items";
                    var filename=Guid.NewGuid().ToString()+"-"+item.ImageUrl.FileName;
                    var path = Path.Combine(_environment.WebRootPath, uploadlocation, filename);
                    await Task.Run(()=> item.ImageUrl.CopyToAsync(new FileStream(path, FileMode.Create)));
                        Uitem.Image = "~/" + uploadlocation + "/" + filename;
                }
            Uitem.Title = item.Title;
            Uitem.Description = item.Description;
            Uitem.Price = item.Price;
            Uitem.CategoryId = item.CategoryId;
                if (item.SubCategoryId > 0)
                {
                    Uitem.SubCategoryId = item.SubCategoryId;
                }

            

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Item.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) 
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            ViewBag.cat = new SelectList(await _db.Category.ToListAsync(), "Id", "Title", item.CategoryId);
            ViewBag.subcat = new SelectList(await _db.Subcategory.ToListAsync(), "Id", "Title", item.SubCategoryId);
            ItemViewModel it = new ItemViewModel() {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Price = item.Price,
                Image=item.Image,
                CategoryId = item.CategoryId,
                SubCategoryId = item.SubCategoryId,
            };
            return View(it);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(ItemViewModel item)
        {
            if (item == null)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            var Ditem = await _db.Item.FirstOrDefaultAsync(x => x.Id == item.Id);
            if (Ditem == null)
            {
                TempData[OperationResult.Error] = "Data not found";
                return RedirectToAction("Index");
            }
            if (Ditem.Image != null)
            {
                var reletiv = Ditem.Image.Replace("~/",string.Empty);
                var apsolute = Path.Combine(_environment.WebRootPath, reletiv);
                if (apsolute != null)
                {
                    System.IO.File.Delete(apsolute);
                }
            }
            _db.Remove(Ditem);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
