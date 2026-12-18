# Amba Ayurvedic Bath Soap - ASP.NET Core MVC (C#, no database)

A small e-commerce style website for "Amba Ayurvedic Bath Soap".
All data lives in memory: the product list is a C# list, the cart is stored in the visitor's session,
and orders/contact messages are kept in singleton in-memory stores (cleared when the app restarts).

## Requirements
- .NET 8 SDK (https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.8+) or VS Code with the C# Dev Kit

## Run
```
cd AmbaSoap
dotnet run
```
Open the URL shown in the console (https://localhost:7155 by default).
In Visual Studio: open `AmbaSoap.csproj` (File > Open > Project) and press F5.

## Pages
| URL                    | Page                              |
|------------------------|-----------------------------------|
| /                      | Home                              |
| /Products              | All products (`?q=neem`, `?category=Floor Cleaner`) |
| /Products/Details/1    | Product details                   |
| /Home/Ingredients      | Herbs and ingredients             |
| /Home/About            | Our story                         |
| /Cart                  | Shopping cart                     |
| /Cart/Checkout         | Checkout (Cash on Delivery)       |
| /Contact               | Contact form                      |
| /Admin/Login           | Admin sign-in                     |
| /Admin                 | Order management (admin only)     |
| /Admin/Report          | Order report for the chosen filter |
| /Admin/Products        | Edit prices / hide products        |

## Where to change things
- Products, prices, colours: `App_Data/products.json` (created from the defaults in `Services/ProductService.cs` on first run, then the JSON file is the source of truth; delete it to reseed)
- Shipping rule (free above Rs. 499, else Rs. 49): `Services/CartService.cs`
- Colours/fonts: `wwwroot/css/site.css` (CSS variables at the top)
- Contact details in footer: `Views/Shared/_Layout.cshtml`, `Views/Contact/Index.cshtml`

## Admin and JSON data
All data is stored as JSON in `App_Data/` (outside `wwwroot`, so it is not served to browsers):
- `products.json` - product catalogue
- `orders.json` - customer orders, including per-item `dispatched` and `dispatchDate`
- `admins.json` - admin logins (salted PBKDF2 password hashes, never plain text)

On first run a default admin is created: username `admin`, password `Admin@123`. Change it before going live.
To set a new password, delete `App_Data/admins.json` after changing `DefaultPassword` in `Services/AdminUserStore.cs`, or replace the entry's `salt`/`passwordHash` using `AdminUserStore.CreateUser`.
Back up `App_Data/` regularly; it contains customer details.

## Note
Cosmetic soap descriptions avoid medical claims. Replace the sample address, phone and email with real business details.
