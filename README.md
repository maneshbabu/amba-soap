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

## Deploy for free on Render
The repository includes a `Dockerfile` and `render.yaml` for a free Render web service named `amba`.
To deploy, push this project to a GitHub repository, then create a Blueprint in the Render dashboard
and connect that repository. Render will read `render.yaml` and build the site from the Dockerfile.
If the service name is unavailable, choose another name in the Blueprint.

Render's free service may spin down while idle. This app stores carts, orders, and contact messages
in memory, so those records are not durable and can be lost when the service restarts.

## Pages
| URL                    | Page                              |
|------------------------|-----------------------------------|
| /                      | Home                              |
| /Products              | All soaps (with search `?q=neem`) |
| /Products/Details/1    | Product details                   |
| /Home/Ingredients      | Herbs and ingredients             |
| /Home/About            | Our story                         |
| /Cart                  | Shopping cart                     |
| /Cart/Checkout         | Checkout (Cash on Delivery)       |
| /Contact               | Contact form                      |

## Where to change things
- Products, prices, colours: `Services/ProductService.cs`
- Shipping rule (free above Rs. 499, else Rs. 49): `Services/CartService.cs`
- Colours/fonts: `wwwroot/css/site.css` (CSS variables at the top)
- Contact details in footer: `Views/Shared/_Layout.cshtml`, `Views/Contact/Index.cshtml`

## Note
Cosmetic soap descriptions avoid medical claims. Replace the sample address, phone and email with real business details.
