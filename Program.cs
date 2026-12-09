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

// In-memory data services
builder.Services.AddSingleton<IProductService, ProductService>();   // product catalogue (static list)
builder.Services.AddSingleton<IOrderStore, OrderStore>();           // orders kept in memory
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
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
