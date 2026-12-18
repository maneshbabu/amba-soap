using AmbaSoap.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC + Razor views
builder.Services.AddControllersWithViews();

// Session is used to hold the shopping cart (no database anywhere in this project)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".Amba.Session";
});
builder.Services.AddHttpContextAccessor();

// Admin sign-in (cookie based)
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/Login";
        options.Cookie.Name = ".Amba.Admin";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Data services (JSON files in App_Data)
builder.Services.AddSingleton<IProductService, ProductService>();   // App_Data/products.json
builder.Services.AddSingleton<IOrderStore, OrderStore>();           // App_Data/orders.json
builder.Services.AddSingleton<IAdminUserStore, AdminUserStore>();   // App_Data/admins.json
builder.Services.AddSingleton<IMessageStore, MessageStore>();       // contact messages kept in memory
builder.Services.AddScoped<ICartService, CartService>();            // per-visitor cart (session)

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
