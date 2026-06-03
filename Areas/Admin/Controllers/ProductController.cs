using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation4.Areas.Admin.ViewModels.Product;
using Simulation4.DAL;
using Simulation4.Models;
using Simulation4.Utilities.Images;

namespace Simulation4.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products.Include(p=>p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await  _db.Categories.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if(!ModelState.IsValid) return View(productVM);
            if(productVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "File is required");
            }
            if (!productVM.ImageFile.ContentType.Contains("/image"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
            }
            if(productVM.ImageFile.Length> 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File can not exceed 2MB");
            }
            Product? product = new Product()
            {
                Name = productVM.Name,
                Description = productVM.Description,
                Price = productVM.Price,
                CategoryId = productVM.CategoryId,
                ImageUrl= productVM.ImageFile.SaveImage(_env,"uploads/products")
            };
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            Product? product = await _db.Products.FindAsync(id);
            UpdateProductVM productVM = new UpdateProductVM()
            {
                Name = product.Name,
                Description = product.Description,
                Price= product.Price,
                CategoryId= product.CategoryId,
                ImageUrl= product.ImageUrl
            };
            if (!ModelState.IsValid) return View(productVM);
            await _db.SaveChangesAsync();
          return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVM productVM)
        {
            ViewBag.Categories = await  _db.Categories.ToListAsync();
            if (!ModelState.IsValid) return View(productVM);
            if (productVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "File is required");
            }
            if (!productVM.ImageFile.ContentType.Contains("/image"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
            }
            if (productVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File can not exceed 2MB");
            }

            Product? oldProduct = await _db.Products.FirstOrDefaultAsync(p=>p.Id == productVM.Id);
            oldProduct.Name= productVM.Name;
            oldProduct.Description= productVM.Description;
            oldProduct.Price= productVM.Price;
            oldProduct.CategoryId = productVM.CategoryId;
            if (productVM.ImageFile is not null)
            {
                oldProduct.ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products");
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            Product? product = await _db.Products.FindAsync(id);
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            Product? product = await _db.Products.FindAsync(id);
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
