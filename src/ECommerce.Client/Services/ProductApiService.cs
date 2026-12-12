using System.Net.Http.Json;
using ECommerce.Client.Models;

namespace ECommerce.Client.Services;

/// <summary>
/// Talks to the ASP.NET Core Web API (src/ECommerce.Api) over REST:
///   GET    /api/products
///   POST   /api/products
///   PUT    /api/products/{id}
///   DELETE /api/products/{id}
///   POST   /api/auth/login
///
/// GitHub Pages is static hosting, so when no API base address is configured
/// (wwwroot/appsettings.json -> "ApiBaseUrl"), the service falls back to an
/// in-browser demo data store with the same operations, so the published
/// site stays fully interactive. Point ApiBaseUrl at a deployed API to use
/// the real REST endpoints without changing any UI code.
/// </summary>
public class ProductApiService
{
    private readonly HttpClient _http;
    private readonly string? _apiBaseUrl;
    private List<Product> _demoProducts = Seed();
    private int _nextId = 100;

    public ProductApiService(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _apiBaseUrl = configuration["ApiBaseUrl"];
    }

    public bool UsingLiveApi => !string.IsNullOrWhiteSpace(_apiBaseUrl);

    public async Task<List<Product>> GetProductsAsync()
    {
        if (UsingLiveApi)
        {
            var products = await _http.GetFromJsonAsync<List<Product>>($"{_apiBaseUrl}/api/products");
            return products ?? new List<Product>();
        }

        await Task.Delay(150); // simulate network latency
        return _demoProducts.Select(Clone).ToList();
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        if (UsingLiveApi)
        {
            var response = await _http.PostAsJsonAsync($"{_apiBaseUrl}/api/products", product);
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<Product>())!;
        }

        await Task.Delay(120);
        product.Id = _nextId++;
        _demoProducts.Add(Clone(product));
        return Clone(product);
    }

    public async Task UpdateProductAsync(Product product)
    {
        if (UsingLiveApi)
        {
            var response = await _http.PutAsJsonAsync($"{_apiBaseUrl}/api/products/{product.Id}", product);
            response.EnsureSuccessStatusCode();
            return;
        }

        await Task.Delay(120);
        var index = _demoProducts.FindIndex(p => p.Id == product.Id);
        if (index >= 0) _demoProducts[index] = Clone(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        if (UsingLiveApi)
        {
            var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/products/{id}");
            response.EnsureSuccessStatusCode();
            return;
        }

        await Task.Delay(120);
        _demoProducts.RemoveAll(p => p.Id == id);
    }

    private static Product Clone(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Category = p.Category,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        ImageUrl = p.ImageUrl,
        Gradient = p.Gradient,
    };

    private static List<Product> Seed() => new()
    {
        new() { Id = 1, Name = "Aurora Wireless Headphones", Category = "Electronics", Description = "Noise cancelling, 40-hour battery, Bluetooth 5.3.", Price = 899m, Stock = 24, ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#2563eb,#06b6d4)" },
        new() { Id = 2, Name = "Nordic Ceramic Dinner Set", Category = "Home", Description = "16-piece stoneware set in soft matte glaze.", Price = 549m, Stock = 40, ImageUrl = "https://images.unsplash.com/photo-1603199506016-b9a594b593c0?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#f59e0b,#ef4444)" },
        new() { Id = 3, Name = "Trail Running Shoes", Category = "Fitness", Description = "Lightweight grip sole for Danish forest trails.", Price = 749m, Stock = 18, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#16a34a,#84cc16)" },
        new() { Id = 4, Name = "Merino Wool Sweater", Category = "Fashion", Description = "Warm, breathable and machine washable.", Price = 649m, Stock = 32, ImageUrl = "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#7c3aed,#ec4899)" },
        new() { Id = 5, Name = "Smart Desk Lamp", Category = "Home", Description = "Dimmable warm-to-cool light with USB-C charging.", Price = 349m, Stock = 55, ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#f97316,#facc15)" },
        new() { Id = 6, Name = "Pulse Fitness Watch", Category = "Electronics", Description = "Heart-rate, sleep and GPS tracking with 14-day battery.", Price = 1299m, Stock = 12, ImageUrl = "https://images.unsplash.com/photo-1579586337278-3befd40fd17a?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#0f172a,#2563eb)" },
        new() { Id = 7, Name = "Canvas Everyday Backpack", Category = "Fashion", Description = "Water-resistant 20L backpack with laptop sleeve.", Price = 499m, Stock = 27, ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#0d9488,#22c55e)" },
        new() { Id = 8, Name = "Pro Yoga Mat", Category = "Fitness", Description = "6mm non-slip mat with alignment lines.", Price = 299m, Stock = 60, ImageUrl = "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?auto=format&fit=crop&w=800&q=80", Gradient = "linear-gradient(135deg,#db2777,#f59e0b)" },
    };
}
