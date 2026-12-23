using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<LearnHub.Data.LearnContext>(o => o.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LearnHubDb;Trusted_Connection=True"));

builder.Services.AddIdentity<Microsoft.AspNetCore.Identity.IdentityUser, Microsoft.AspNetCore.Identity.IdentityRole>(o =>
{
    o.Password.RequiredLength = 6;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireDigit = false;
}).AddEntityFrameworkStores<LearnHub.Data.LearnContext>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/Login";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LearnHub.Data.LearnContext>();
    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new LearnHub.Models.Category { Name = "Programming" },
            new LearnHub.Models.Category { Name = "Data Science" },
            new LearnHub.Models.Category { Name = "Design" },
            new LearnHub.Models.Category { Name = "Languages" });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Microsoft.AspNetCore.Identity.IdentityUser>>();

    foreach (var r in new[] { "Admin", "Student" })
        if (!roles.RoleExistsAsync(r).GetAwaiter().GetResult())
            roles.CreateAsync(new Microsoft.AspNetCore.Identity.IdentityRole(r)).GetAwaiter().GetResult();

    if (users.FindByEmailAsync("admin@learnhub.com").GetAwaiter().GetResult() == null)
    {
        var admin = new Microsoft.AspNetCore.Identity.IdentityUser { UserName = "admin@learnhub.com", Email = "admin@learnhub.com", EmailConfirmed = true };
        users.CreateAsync(admin, "Admin123!").GetAwaiter().GetResult();
        users.AddToRoleAsync(admin, "Admin").GetAwaiter().GetResult();
    }
}

app.Run();



