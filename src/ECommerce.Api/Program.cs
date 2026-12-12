var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

var products = new List<Product>
{
    new(1, "Aurora Wireless Headphones", "Electronics", "Noise cancelling, 40-hour battery, Bluetooth 5.3.", 899m, 24, "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=800&q=80"),
    new(2, "Nordic Ceramic Dinner Set", "Home", "16-piece stoneware set in soft matte glaze.", 549m, 40, "https://images.unsplash.com/photo-1603199506016-b9a594b593c0?auto=format&fit=crop&w=800&q=80"),
    new(3, "Trail Running Shoes", "Fitness", "Lightweight grip sole for Danish forest trails.", 749m, 18, "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=800&q=80"),
    new(4, "Merino Wool Sweater", "Fashion", "Warm, breathable and machine washable.", 649m, 32, "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?auto=format&fit=crop&w=800&q=80"),
    new(5, "Smart Desk Lamp", "Home", "Dimmable warm-to-cool light with USB-C charging.", 349m, 55, "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=800&q=80"),
    new(6, "Pulse Fitness Watch", "Electronics", "Heart-rate, sleep and GPS tracking with 14-day battery.", 1299m, 12, "https://images.unsplash.com/photo-1579586337278-3befd40fd17a?auto=format&fit=crop&w=800&q=80"),
    new(7, "Canvas Everyday Backpack", "Fashion", "Water-resistant 20L backpack with laptop sleeve.", 499m, 27, "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=800&q=80"),
    new(8, "Pro Yoga Mat", "Fitness", "6mm non-slip mat with alignment lines.", 299m, 60, "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?auto=format&fit=crop&w=800&q=80"),
};
var nextId = 100;

app.MapGet("/", () => Results.Ok(new { name = "E-Commerce API", version = "1.0" }));

app.MapGet("/api/products", () => Results.Ok(products));

app.MapGet("/api/products/{id:int}", (int id) =>
    products.FirstOrDefault(p => p.Id == id) is { } product
        ? Results.Ok(product)
        : Results.NotFound());

app.MapPost("/api/products", (ProductInput input) =>
{
    var product = new Product(nextId++, input.Name, input.Category, input.Description, input.Price, input.Stock, input.ImageUrl ?? string.Empty);
    products.Add(product);
    return Results.Created($"/api/products/{product.Id}", product);
});

app.MapPut("/api/products/{id:int}", (int id, ProductInput input) =>
{
    var index = products.FindIndex(p => p.Id == id);
    if (index < 0) return Results.NotFound();
    products[index] = new Product(id, input.Name, input.Category, input.Description, input.Price, input.Stock, input.ImageUrl ?? string.Empty);
    return Results.Ok(products[index]);
});

app.MapDelete("/api/products/{id:int}", (int id) =>
    products.RemoveAll(p => p.Id == id) > 0 ? Results.NoContent() : Results.NotFound());

// Demo authentication. In production, verify against a user store and
// return a signed JWT with role claims for the Admin Dashboard.
app.MapPost("/api/auth/login", (LoginInput input) =>
    (input.Email.Trim().ToLowerInvariant(), input.Password) switch
    {
        ("admin@shop.dk", "admin123") => Results.Ok(new { email = input.Email, name = "Admin", isAdmin = true }),
        ("user@shop.dk", "user123") => Results.Ok(new { email = input.Email, name = "Customer", isAdmin = false }),
        _ => Results.Unauthorized(),
    });

app.Run();

record Product(int Id, string Name, string Category, string Description, decimal Price, int Stock, string ImageUrl);
record ProductInput(string Name, string Category, string Description, decimal Price, int Stock, string? ImageUrl);
record LoginInput(string Email, string Password);
