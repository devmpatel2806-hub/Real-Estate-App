using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Data;
using RealEstateApp.Models;
using RealEstateApp.ViewModels;

namespace RealEstateApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager) : Controller
    {
        public async Task<IActionResult> Dashboard()
        {
            var allUsers = await userManager.Users.ToListAsync();
            var agents   = new List<ApplicationUser>();
            foreach (var u in allUsers)
                if (await userManager.IsInRoleAsync(u, "Agent")) agents.Add(u);

            var vm = new AdminDashboardViewModel
            {
                TotalProperties   = await db.Properties.CountAsync(),
                PendingProperties = await db.Properties.CountAsync(p => p.Status == "Pending"),
                TotalUsers        = allUsers.Count,
                TotalAgents       = agents.Count,
                TotalEnquiries    = await db.Enquiries.CountAsync(),
                RecentProperties  = await db.Properties
                    .Include(p => p.Agent).Include(p => p.Images)
                    .OrderByDescending(p => p.CreatedAt).Take(5).ToListAsync()
            };
            return View(vm);
        }

        public async Task<IActionResult> Properties(string status = "All")
        {
            var query = db.Properties.Include(p => p.Agent).Include(p => p.Images).AsQueryable();
            if (status != "All") query = query.Where(p => p.Status == status);
            ViewBag.Status = status;
            return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> ApproveProperty(int id)
        {
            var prop = await db.Properties.FindAsync(id);
            if (prop != null) { prop.Status = "Approved"; await db.SaveChangesAsync(); }
            return RedirectToAction("Properties");
        }

        [HttpPost]
        public async Task<IActionResult> RejectProperty(int id)
        {
            var prop = await db.Properties.FindAsync(id);
            if (prop != null) { prop.Status = "Rejected"; await db.SaveChangesAsync(); }
            return RedirectToAction("Properties");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var prop = await db.Properties.FindAsync(id);
            if (prop != null) { db.Properties.Remove(prop); await db.SaveChangesAsync(); }
            return RedirectToAction("Properties");
        }

        public async Task<IActionResult> Users()
        {
            var users     = await userManager.Users.ToListAsync();
            var userRoles = new Dictionary<string, IList<string>>();
            foreach (var u in users)
                userRoles[u.Id] = await userManager.GetRolesAsync(u);
            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user != null) await userManager.DeleteAsync(user);
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Enquiries()
        {
            var enquiries = await db.Enquiries
                .Include(e => e.Property).Include(e => e.User)
                .OrderByDescending(e => e.CreatedAt).ToListAsync();
            return View(enquiries);
        }
    }
}
