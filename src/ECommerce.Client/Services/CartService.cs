using ECommerce.Client.Models;

namespace ECommerce.Client.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;
    public int Count => _items.Sum(i => i.Quantity);
    public decimal Subtotal => _items.Sum(i => i.Product.Price * i.Quantity);
    public decimal Shipping => Subtotal == 0 || Subtotal >= 499m ? 0m : 39m;
    public decimal Total => Subtotal + Shipping;
    public event Action? Changed;

    public void Add(Product product)
    {
        var existing = _items.FindIndex(i => i.Product.Id == product.Id);
        if (existing >= 0)
            _items[existing] = _items[existing] with { Quantity = _items[existing].Quantity + 1 };
        else
            _items.Add(new CartItem(product, 1));
        Changed?.Invoke();
    }

    public void ChangeQuantity(int productId, int change)
    {
        var index = _items.FindIndex(i => i.Product.Id == productId);
        if (index < 0) return;
        var quantity = _items[index].Quantity + change;
        if (quantity <= 0) _items.RemoveAt(index);
        else _items[index] = _items[index] with { Quantity = quantity };
        Changed?.Invoke();
    }

    public void Remove(int productId)
    {
        _items.RemoveAll(i => i.Product.Id == productId);
        Changed?.Invoke();
    }

    public void Clear()
    {
        _items.Clear();
        Changed?.Invoke();
    }
}
