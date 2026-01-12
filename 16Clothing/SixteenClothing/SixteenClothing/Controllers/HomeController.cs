using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixteenClothing.Contexts;
using SixteenClothing.Models;
using SixteenClothing.ViewModels;

namespace SixteenClothing.Controllers
{
    public class HomeController(ILogger<HomeController> _logger, SixteenClothingDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Select(product => new ProductVM 
            {
                Id = product.Id,
                Title = product.Name,
                Description = product.Description,
                Price = product.Price,
                StarCount = product.StarCount,
                ReviewCount = product.ReviewCount,
                ImagePath = product.ImagePath,
            }).ToListAsync();

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
