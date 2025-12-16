using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// =================================================================
// 1. REGISTER SESSION SERVICES
// Add services to the container.
builder.Services.AddControllersWithViews();
// Program.cs

// Add services to the container.
builder.Services.AddControllersWithViews();
// NEW LINE ADDED FOR SESSION ACCESS IN VIEWS
builder.Services.AddHttpContextAccessor(); 
// Configure the session state service...
// Configure the session state service
builder.Services.AddSession(options =>
{
    // Set a short timeout for easy testing (optional)
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    // Make the session cookie essential
    options.Cookie.IsEssential = true;
});
// =================================================================

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// IMPORTANT: The order of middleware matters.
// UseStaticFiles must come before UseRouting.
app.UseStaticFiles(); 

app.UseRouting();

// =================================================================
// 2. ENABLE SESSION MIDDLEWARE
// UseSession must come after UseRouting and before UseEndpoints (or MapControllerRoute)
app.UseSession();
// =================================================================

app.UseAuthorization();

// NOTE: I'm removing the non-standard .MapStaticAssets() and .WithStaticAssets() 
// calls which aren't part of standard ASP.NET Core MVC routing. 
// If these are custom extension methods, you'll need to re-add them, 
// but they might conflict with static file serving. 
// Assuming a standard setup:

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();