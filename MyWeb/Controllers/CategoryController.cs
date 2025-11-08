using DatabaseAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModelClasses;

namespace MyWeb.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext DB;
        public CategoryController(ApplicationDbContext DB)
        {
            this.DB = DB;
        }
        public IActionResult Index()
        {
            var Categories = DB.Categories.ToList();
            return View(Categories);
        }

        [Authorize]
        public IActionResult Upsert(int? id)
        {
            if (id == 0 || id == null)
            {
                return View(new Category());
            }
            else
            {
                var category = DB.Categories.FirstOrDefault(i => i.Id == id);
                return View(category);
            }

        }
        [HttpPost]
        [Authorize]
       
        public async Task<IActionResult> Upsert(int? id, Category category)
        {
            if (!ModelState.IsValid)
            {
           
                return View(category);
            }

            if (id == null || id == 0)
            {
                var founditem = await DB.Categories.FirstOrDefaultAsync(n => n.Name == category.Name);
                if (founditem != null)
                {
                    TempData["AlertMessage"] = category.Name + "is an existing catergory";

                    return RedirectToAction("Index");
                }

                await DB.Categories.AddAsync(category);
                TempData["AlertMessage"] = category.Name + "has Added";

            }
            else
            {
                var c = await DB.Categories.FirstOrDefaultAsync(i => i.Id == id);
                if (c == null)
                {
                    return NotFound();
                }
                c.Name = category.Name;
                c.ImageUrl = category.ImageUrl;
                TempData["AlertMessage"] = category.Name + "has Edited";
            }

            await DB.SaveChangesAsync();
            return RedirectToAction("Index");
        }

       
        public IActionResult Delete(int id)
        {
            var category = DB.Categories.FirstOrDefault(i => i.Id == id);
            return View(category);
        }



        [HttpPost]
        public IActionResult Delete(Category category)
        {
            var c = DB.Categories.FirstOrDefault(i => i.Id == category.Id);
            DB.Categories.Remove(c);
            DB.SaveChanges();
            TempData["AlertMessage"] = category.Name + "has Deleted";
            return RedirectToAction(nameof(Index));
        }


        public IActionResult CategoryProducts(int id)
        {
            var category = DB.Categories
                .Include(c => c.Products) 
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }
    }
}





