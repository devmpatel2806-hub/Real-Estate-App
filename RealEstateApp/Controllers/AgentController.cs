using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Data;
using RealEstateApp.Models;
using RealEstateApp.ViewModels;

namespace RealEstateApp.Controllers
{
    [Authorize(Roles = "Agent")]
    public class AgentController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env) : Controller
    {
        public async Task<IActionResult> Dashboard()
        {
            var user = await userManager.GetUserAsync(User);
            var props = await db.Properties
                .Include(p => p.Images)
                .Include(p => p.Enquiries)
                .Where(p => p.AgentId == user!.Id)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(props);
        }

        [HttpGet]
        public IActionResult AddProperty() => View(new PropertyViewModel());

        [HttpPost]
        public async Task<IActionResult> AddProperty(PropertyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.GetUserAsync(User);
            var property = new Property
            {
                Title        = model.Title,
                Description  = model.Description,
                Price        = model.Price,
                City         = model.City,
                Address      = model.Address,
                PropertyType = model.PropertyType,
                ListingType  = model.ListingType,
                Bedrooms     = model.Bedrooms,
                Bathrooms    = model.Bathrooms,
                Area         = model.Area,
                AgentId      = user!.Id,
                Status       = "Pending"
            };
            db.Properties.Add(property);
            await db.SaveChangesAsync();

            if (model.Images != null && model.Images.Any())
            {
                bool first = true;
                foreach (var img in model.Images)
                {
                    if (img.Length > 0)
                    {
                        var filename = Guid.NewGuid() + Path.GetExtension(img.FileName);
                        var path     = Path.Combine(env.WebRootPath, "images", "properties", filename);
                        using var stream = new FileStream(path, FileMode.Create);
                        await img.CopyToAsync(stream);
                        db.PropertyImages.Add(new PropertyImage
                        {
                            PropertyId = property.Id,
                            ImageUrl   = "/images/properties/" + filename,
                            IsPrimary  = first
                        });
                        first = false;
                    }
                }
                await db.SaveChangesAsync();
            }

            TempData["Success"] = "Property submitted for approval!";
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> EditProperty(int id)
        {
            var user = await userManager.GetUserAsync(User);
            var prop = await db.Properties.Include(p => p.Images)
                                          .FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);
            if (prop == null) return NotFound();

            var model = new PropertyViewModel
            {
                Id           = prop.Id,
                Title        = prop.Title,
                Description  = prop.Description,
                Price        = prop.Price,
                City         = prop.City,
                Address      = prop.Address,
                PropertyType = prop.PropertyType,
                ListingType  = prop.ListingType,
                Bedrooms     = prop.Bedrooms,
                Bathrooms    = prop.Bathrooms,
                Area         = prop.Area,
                ExistingImages = prop.Images.Select(i => i.ImageUrl).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditProperty(PropertyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await userManager.GetUserAsync(User);
            var prop = await db.Properties.FirstOrDefaultAsync(p => p.Id == model.Id && p.AgentId == user!.Id);
            if (prop == null) return NotFound();

            prop.Title        = model.Title;
            prop.Description  = model.Description;
            prop.Price        = model.Price;
            prop.City         = model.City;
            prop.Address      = model.Address;
            prop.PropertyType = model.PropertyType;
            prop.ListingType  = model.ListingType;
            prop.Bedrooms     = model.Bedrooms;
            prop.Bathrooms    = model.Bathrooms;
            prop.Area         = model.Area;
            prop.Status       = "Pending";

            if (model.Images != null)
            {
                foreach (var img in model.Images)
                {
                    if (img.Length > 0)
                    {
                        var filename = Guid.NewGuid() + Path.GetExtension(img.FileName);
                        var path     = Path.Combine(env.WebRootPath, "images", "properties", filename);
                        using var stream = new FileStream(path, FileMode.Create);
                        await img.CopyToAsync(stream);
                        db.PropertyImages.Add(new PropertyImage
                        {
                            PropertyId = prop.Id,
                            ImageUrl   = "/images/properties/" + filename
                        });
                    }
                }
            }

            await db.SaveChangesAsync();
            TempData["Success"] = "Property updated!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var user = await userManager.GetUserAsync(User);
            var prop = await db.Properties.FirstOrDefaultAsync(p => p.Id == id && p.AgentId == user!.Id);
            if (prop != null) { db.Properties.Remove(prop); await db.SaveChangesAsync(); }
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> Enquiries()
        {
            var user = await userManager.GetUserAsync(User);
            var enquiries = await db.Enquiries
                .Include(e => e.Property)
                .Include(e => e.User)
                .Where(e => e.Property!.AgentId == user!.Id)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
            return View(enquiries);
        }
    }
}
