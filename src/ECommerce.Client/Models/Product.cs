namespace ECommerce.Client.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Gradient { get; set; } = "linear-gradient(135deg,#2563eb,#7c3aed)";

    public string Initials =>
        string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2).Select(word => char.ToUpperInvariant(word[0])));
}

public record CartItem(Product Product, int Quantity);

public record UserAccount(string Email, string Name, bool IsAdmin);
