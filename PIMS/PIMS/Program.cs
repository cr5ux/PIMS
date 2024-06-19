using Microsoft.AspNetCore.Identity;
using Patient_IMS.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<DataContext>();

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<DataContext>();

builder.Services.ConfigureApplicationCookie(opts =>
                {
                    opts.AccessDeniedPath = "/Home/AccessDenied";
                    opts.LoginPath = "/Medical/SignIn";
                    
                    
                });

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseSession();

app.MapControllerRoute(
    name: "default",
        pattern: "{controller=Medical}/{action=signIn}/{id?}");
//pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
