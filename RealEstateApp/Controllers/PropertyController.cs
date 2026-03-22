using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Data;
using RealEstateApp.Models;
using RealEstateApp.ViewModels;

namespace RealEstateApp.Controllers
{
    public class PropertyController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager) : Controller
    {
        public async Task<IActionResult> Details(int id)
        {
            var property = await db.Properties
                .Include(p => p.Images)
                .Include(p => p.Agent)
                .Include(p => p.Enquiries)
                .FirstOrDefaultAsync(p => p.Id == id && p.Status == "Approved");

            if (property == null) return NotFound();
            return View(property);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Enquire(EnquiryViewModel model)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var enquiry = new Enquiry
            {
                PropertyId   = model.PropertyId,
                UserId       = user.Id,
                Message      = model.Message,
                ContactPhone = model.ContactPhone
            };
            db.Enquiries.Add(enquiry);
            await db.SaveChangesAsync();
            TempData["Success"] = "Your enquiry has been sent!";
            return RedirectToAction("Details", new { id = model.PropertyId });
        }
    }
}
