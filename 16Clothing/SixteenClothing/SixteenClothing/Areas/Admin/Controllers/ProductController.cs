using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SixteenClothing.Contexts;
using SixteenClothing.Models;
using SixteenClothing.ViewModels;

namespace SixteenClothing.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class ProductController(SixteenClothingDbContext _context, IWebHostEnvironment _webHostEnvironment) : Controller
    {
        [Area("Admin")]
        [AutoValidateAntiforgeryToken]
        public IActionResult Index()
        {
            var products = _context.Products.Select(product => new ProductVM 
            {
                Id = product.Id,
                Title = product.Name,
                Description = product.Description,
                Price = product.Price,
                StarCount = product.StarCount,
                ReviewCount = product.ReviewCount,
                ImagePath = product.ImagePath,
            }).ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            if (vm.Image == null) 
            {
                ModelState.AddModelError("Image", "Şəkil boş qala bilməz! Bir şəkil seçin.");
                return View(vm);
            }

            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
            string path = Path.Combine(wwwRootPath, "assets", "images", fileName);

            using (var fileStream = new FileStream(path, FileMode.Create)) 
            {
                await vm.Image.CopyToAsync(fileStream);
            }

            Product product = new Product()
            {
                Name = vm.Title,
                Description = vm.Description,
                Price = vm.Price,
                StarCount = vm.StarCount,
                ReviewCount = vm.ReviewCount,
                ImagePath = fileName
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        { 
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "images");
                string fullPath = Path.Combine(folderPath, product.ImagePath);

                if (System.IO.File.Exists(fullPath)) 
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id) 
        {
            var product = await _context.Products.FindAsync(id);

            if ( product == null)
                return BadRequest();

            ProductVM vm = new ProductVM() 
            {
                Id = product.Id,
                Title = product.Name,
                Description = product.Description,
                Price = product.Price,
                StarCount = product.StarCount,
                ReviewCount = product.ReviewCount,
                ImagePath = product.ImagePath,
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ProductVM vm) 
        {
            if (!ModelState.IsValid)
                return View(vm);

            var existProduct = await _context.Products.FindAsync(vm.Id);

            if (existProduct == null)
                return NotFound();

            if (vm.Image != null) 
            {
                if (!string.IsNullOrEmpty(existProduct.ImagePath)) 
                {
                    string oldPath =Path.Combine(_webHostEnvironment.WebRootPath, "assets", "images", existProduct.ImagePath);
                    if (System.IO.File.Exists(oldPath)) 
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string newFileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
                string newPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "images", newFileName);

                using (var fileStream = new FileStream(newPath, FileMode.Create)) 
                {
                    await vm.Image.CopyToAsync(fileStream);
                }

                existProduct.ImagePath = newFileName;
            }

            existProduct.Name = vm.Title;
            existProduct.Description = vm.Description;
            existProduct.Price = vm.Price;
            existProduct.ReviewCount = vm.ReviewCount;
            existProduct.StarCount = vm.StarCount;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }
}
