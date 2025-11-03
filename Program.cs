using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DisasterAlleviationFoundation.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw
    new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// ▼▼▼ IDENTITY AND DBCONTEXT SETUP (ONLY ONCE) ▼▼▼
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();
// ▲▲▲ END OF SETUP ▲▲▲

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ← ADD THIS LINE (Important for Identity)
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // ← ADD THIS LINE (Important for Identity pages)
app.MapRazorPages(); // Make sure this line is there

app.Run();
