var builder = WebApplication.CreateBuilder(args);

// Make appsettings.json available
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Add MVC services
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Enable static files (very important for loading user.js)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// MVC Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=User}/{action=create}/{id?}"); // User/Index as startup

app.Run();
