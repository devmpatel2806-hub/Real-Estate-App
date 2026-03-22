using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Data;
using RealEstateApp.ViewModels;

namespace RealEstateApp.Controllers
{
    public class HomeController(ApplicationDbContext db) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var featured = await db.Properties
                .Include(p => p.Images)
                .Include(p => p.Agent)
                .Where(p => p.Status == "Approved")
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync();
            return View(featured);
        }

        public async Task<IActionResult> Search(PropertySearchViewModel model)
        {
            var query = db.Properties
                .Include(p => p.Images)
                .Include(p => p.Agent)
                .Where(p => p.Status == "Approved")
                .AsQueryable();

            if (!string.IsNullOrEmpty(model.City))
                query = query.Where(p => p.City.Contains(model.City));
            if (!string.IsNullOrEmpty(model.PropertyType))
                query = query.Where(p => p.PropertyType == model.PropertyType);
            if (!string.IsNullOrEmpty(model.ListingType))
                query = query.Where(p => p.ListingType == model.ListingType);
            if (model.MinPrice.HasValue)
                query = query.Where(p => p.Price >= model.MinPrice);
            if (model.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= model.MaxPrice);
            if (model.MinBedrooms.HasValue)
                query = query.Where(p => p.Bedrooms >= model.MinBedrooms);

            model.Properties = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(model);
        }

        public IActionResult Privacy() => View();
    }
}
