using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Data;
using RealEstateApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit           = true;   // must have 0-9
    options.Password.RequiredLength         = 8;      // minimum 8 chars
    options.Password.RequireNonAlphanumeric = true;   // must have @$!%*?&
    options.Password.RequireUppercase       = true;   // must have A-Z
    options.Password.RequireLowercase       = true;   // must have a-z
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath        = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ═══════════════════════════════════════════════════════════════
//  DATABASE SEED
// ═══════════════════════════════════════════════════════════════
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleMgr  = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userMgr  = services.GetRequiredService<UserManager<ApplicationUser>>();
    var db       = services.GetRequiredService<ApplicationDbContext>();

    // Create DB tables if they don't exist
    db.Database.EnsureCreated();

    // ── 1. Roles ────────────────────────────────────────────────
    foreach (var r in new[] { "Admin", "Agent", "User" })
        if (!await roleMgr.RoleExistsAsync(r))
            await roleMgr.CreateAsync(new IdentityRole(r));

    // ── 2. Admin user ───────────────────────────────────────────
    if (await userMgr.FindByEmailAsync("admin@realestate.com") == null)
    {
        var admin = new ApplicationUser
        {
            FullName       = "Admin User",
            UserName       = "admin@realestate.com",
            Email          = "admin@realestate.com",
            EmailConfirmed = true
        };
        await userMgr.CreateAsync(admin, "Admin@123");
        await userMgr.AddToRoleAsync(admin, "Admin");
    }

    // ── 3. Agent user ───────────────────────────────────────────
    if (await userMgr.FindByEmailAsync("agent@realestate.com") == null)
    {
        var agent = new ApplicationUser
        {
            FullName       = "Rajesh Kumar",
            UserName       = "agent@realestate.com",
            Email          = "agent@realestate.com",
            EmailConfirmed = true,
            Phone          = "9876543210"
        };
        await userMgr.CreateAsync(agent, "Agent@123");
        await userMgr.AddToRoleAsync(agent, "Agent");
    }

    // ── 4. Seed 6 properties – each with its OWN image ──────────
    //
    //  IMAGE FILES (already in wwwroot/images/properties/):
    //    property1.jpg  →  Modern 3BHK Apartment
    //    property2.jpg  →  Luxury Villa with Pool
    //    property3.jpg  →  2BHK Flat for Rent
    //    property4.jpg  →  Commercial Office Space
    //    property5.jpg  →  Residential Plot
    //    property6.jpg  →  Studio Apartment for Rent
    //
    var agentUser = await userMgr.FindByEmailAsync("agent@realestate.com");

    // Always clear old seed data so any changes in Program.cs take effect immediately
    if (agentUser != null && db.Properties.Any())
    {
        db.PropertyImages.RemoveRange(db.PropertyImages);
        db.Properties.RemoveRange(db.Properties);
        await db.SaveChangesAsync();
    }

    if (agentUser != null && !db.Properties.Any())
    {
        // ── Property 1 ──────────────────────────────────────────
        var p1 = new Property
        {
            Title        = "Modern 3BHK Apartment",
            Description  = "Spacious 3BHK apartment with modular kitchen, vitrified tiles, 2 covered car parking and 24/7 security. Located in prime area with easy access to schools, hospitals and metro station. Society has swimming pool, gym and children play area.",
            Price        = 4500000,
            City         = "Mumbai",
            Address      = "Andheri West, Mumbai",
            PropertyType = "Apartment",
            ListingType  = "Sale",
            Bedrooms     = 3,
            Bathrooms    = 2,
            Area         = 1200,
            Status       = "Approved",
            AgentId      = agentUser.Id,
            CreatedAt    = DateTime.Now.AddDays(-5)
        };
        db.Properties.Add(p1);
        await db.SaveChangesAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = p1.Id, ImageUrl = "/images/properties/property5.jpg", IsPrimary = true });
        await db.SaveChangesAsync();

        // ── Property 2 ──────────────────────────────────────────
        var p2 = new Property
        {
            Title        = "Luxury Villa with Pool",
            Description  = "Stunning 5BHK luxury villa with private swimming pool, landscaped garden, home theatre and servant quarters. Inside premium gated community with 24/7 security, clubhouse, gym and party lawn.",
            Price        = 15000000,
            City         = "Pune",
            Address      = "Koregaon Park, Pune",
            PropertyType = "Villa",
            ListingType  = "Sale",
            Bedrooms     = 5,
            Bathrooms    = 4,
            Area         = 4000,
            Status       = "Approved",
            AgentId      = agentUser.Id,
            CreatedAt    = DateTime.Now.AddDays(-10)
        };
        db.Properties.Add(p2);
        await db.SaveChangesAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = p2.Id, ImageUrl = "/images/properties/property4.jpg", IsPrimary = true });
        await db.SaveChangesAsync();

        // ── Property 3 ──────────────────────────────────────────
        var p3 = new Property
        {
            Title        = "2BHK Flat for Rent",
            Description  = "Well maintained 2BHK apartment on 5th floor with beautiful city view. Semi-furnished with built-in wardrobes, AC in master bedroom and modular kitchen. Located near SG Highway, very convenient for IT professionals.",
            Price        = 25000,
            City         = "Ahmedabad",
            Address      = "Satellite, Ahmedabad",
            PropertyType = "Apartment",
            ListingType  = "Rent",
            Bedrooms     = 2,
            Bathrooms    = 1,
            Area         = 850,
            Status       = "Approved",
            AgentId      = agentUser.Id,
            CreatedAt    = DateTime.Now.AddDays(-3)
        };
        db.Properties.Add(p3);
        await db.SaveChangesAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = p3.Id, ImageUrl = "/images/properties/property6.jpg", IsPrimary = true });
        await db.SaveChangesAsync();

        // ── Property 4 ──────────────────────────────────────────
        var p4 = new Property
        {
            Title        = "Commercial Office Space",
            Description  = "Premium ready-to-move office space in the heart of business district. Features reception area, 10 private cabins, large conference room, pantry and 3 washrooms. Glass facade, central AC and power backup.",
            Price        = 8000000,
            City         = "Delhi",
            Address      = "Connaught Place, New Delhi",
            PropertyType = "Commercial",
            ListingType  = "Sale",
            Bedrooms     = 0,
            Bathrooms    = 2,
            Area         = 2000,
            Status       = "Approved",
            AgentId      = agentUser.Id,
            CreatedAt    = DateTime.Now.AddDays(-7)
        };
        db.Properties.Add(p4);
        await db.SaveChangesAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = p4.Id, ImageUrl = "/images/properties/property3.jpg", IsPrimary = true });
        await db.SaveChangesAsync();

        // ── Property 5 ──────────────────────────────────────────
        var p5 = new Property
        {
            Title        = "Residential Plot - RERA Approved",
            Description  = "RERA approved NA residential plot in fast developing area of Adajan. Clear title with all government approvals done. Road-facing corner plot with 30ft wide road access. Ideal for building your dream home.",
            Price        = 2000000,
            City         = "Surat",
            Address      = "Adajan, Surat",
            PropertyType = "Plot",
            ListingType  = "Sale",
            Bedrooms     = 0,
            Bathrooms    = 0,
            Area         = 1500,
            Status       = "Approved",
            AgentId      = agentUser.Id,
            CreatedAt    = DateTime.Now.AddDays(-15)
        };
        db.Properties.Add(p5);
        await db.SaveChangesAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = p5.Id, ImageUrl = "/images/properties/property1.jpg", IsPrimary = true });
        await db.SaveChangesAsync();

        // ── Property 6 ──────────────────────────────────────────
        var p6 = new Property
        {
            Title        = "Studio Apartment for Rent",
            Description  = "Cozy fully furnished studio apartment just 5 minutes from metro station and major IT parks. Includes bed, sofa, refrigerator, washing machine, microwave and high-speed WiFi. Ideal for working professionals and students.",
            Price        = 12000,
            City         = "Bangalore",
            Address      = "Indiranagar, Bangalore",
            PropertyType = "Apartment",
            ListingType  = "Rent",
            Bedrooms     = 1,
            Bathrooms    = 1,
            Area         = 450,
            Status       = "Approved",
            AgentId      = agentUser.Id,
            CreatedAt    = DateTime.Now.AddDays(-2)
        };
        db.Properties.Add(p6);
        await db.SaveChangesAsync();
        db.PropertyImages.Add(new PropertyImage { PropertyId = p6.Id, ImageUrl = "/images/properties/property2.jpg", IsPrimary = true });
        await db.SaveChangesAsync();
    }
}

// ═══════════════════════════════════════════════════════════════
//  MIDDLEWARE PIPELINE
// ═══════════════════════════════════════════════════════════════
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
