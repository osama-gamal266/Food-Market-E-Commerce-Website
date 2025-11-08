
//using DatabaseAccess;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using ModelClasses;
//using System.IO;
//using System.Threading.Tasks;

//namespace MyWeb.Controllers
//{
//    [Authorize] 
//  public class ProductController : Controller
//    {
//        private readonly ApplicationDbContext DB;
//        private readonly ILogger<ProductController> _logger;

//        public ProductController(
//            ApplicationDbContext db,
//            ILogger<ProductController> logger)
//        {
//            DB = db;
//            _logger = logger;
//        }

//        public IActionResult Index()
//        {
//            var products = DB.Products 
//                .Include(p => p.Category)
//                .Include(p => p.Inventory)
//                .ToList();
//            return View(products);
//        }

//        [HttpGet]
//        public IActionResult Create()
//        {
//            var productVM = new ProductVM
//            {
//                CategoriesList = DB.Categories.Select(c => new SelectListItem // Fixed '_db' to 'DB'
//                {
//                    Text = c.Name,
//                    Value = c.Id.ToString()
//                })
//            };
//            return View(productVM);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(ProductVM productVM)
//        {
//            if (ModelState.IsValid)
//            {
//                using var transaction = await DB.Database.BeginTransactionAsync(); // Fixed '_db' to 'DB'
//                try
//                {
//                    // Handle image upload
//                    if (productVM.HomeImageFile != null)
//                    {
//                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(productVM.HomeImageFile.FileName);
//                        var filePath = Path.Combine("wwwroot/images", fileName);
//                        using (var stream = new FileStream(filePath, FileMode.Create))
//                        {
//                            await productVM.HomeImageFile.CopyToAsync(stream);
//                        }
//                        productVM.Product.HomeImage = "/images/" + fileName;
//                    }

//                    // Save Inventory
//                    DB.Inventories.Add(productVM.Inventory); // Fixed '_db' to 'DB'
//                    await DB.SaveChangesAsync();

//                    // Link Inventory to Product
//                    productVM.Product.InventoryId = productVM.Inventory.Id;

//                    // Save Product
//                    DB.Products.Add(productVM.Product); // Fixed '_db' to 'DB'
//                    await DB.SaveChangesAsync();

//                    await transaction.CommitAsync();
//                    TempData["AlertMessage"] = "Product created successfully!";
//                    return RedirectToAction(nameof(Index));
//                }
//                catch (Exception ex)
//                {
//                    await transaction.RollbackAsync();
//                    _logger.LogError(ex, "Product creation failed");
//                    TempData["AlertMessage"] = "Error: Could not create product. Please try again.";
//                }
//            }

//            // Repopulate dropdown on failure
//            productVM.CategoriesList = DB.Categories.Select(c => new SelectListItem // Fixed '_db' to 'DB'
//            {
//                Text = c.Name,
//                Value = c.Id.ToString()
//            });

//            return View(productVM);
//        }
//    }
//}// Controllers/ProductController.cs
using DatabaseAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ModelClasses;
using System.Threading.Tasks;

namespace MyWeb.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(int? categoryId)
        {
          
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");

           
            IQueryable<Product> query = _context.Products.Include(p => p.Category);

           
            if (categoryId.HasValue && categoryId > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            var products = await query.ToListAsync();
            return View(products);
        }


        public IActionResult Create()
        {
            
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
            }

           
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View(product);
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["AlertMessage"] = "Product updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

      
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["AlertMessage"] = $"{product.Name} has been deleted";
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
    

