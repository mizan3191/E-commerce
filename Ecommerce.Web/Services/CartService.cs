using System.Text.Json;
using Ecommerce.Domain.Dtos;

namespace Ecommerce.Web.Services;

public class CartService
{
    private const string Key = "ec.cart";
    private readonly IHttpContextAccessor _http;

    public CartService(IHttpContextAccessor http) => _http = http;

    private ISession Session =>
        _http.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available in this context.");

    public List<CartLine> GetLines()
    {
        var raw = Session.GetString(Key);
        if (string.IsNullOrEmpty(raw))
            return [];
        return JsonSerializer.Deserialize<List<CartLine>>(raw) ?? [];
    }

    public int TotalQuantity => GetLines().Sum(l => l.Quantity);

    public void Add(int variantId, int quantity = 1)
    {
        quantity = Math.Clamp(quantity, 1, 20);
        var lines = GetLines();
        var existing = lines.FirstOrDefault(l => l.VariantId == variantId);
        if (existing is null)
            lines.Add(new CartLine(variantId, quantity));
        else
            lines[lines.IndexOf(existing)] = existing with { Quantity = Math.Min(20, existing.Quantity + quantity) };
        Save(lines);
    }

    public void SetQuantity(int variantId, int quantity)
    {
        var lines = GetLines();
        var existing = lines.FirstOrDefault(l => l.VariantId == variantId);
        if (existing is null)
            return;

        if (quantity <= 0)
            lines.Remove(existing);
        else
            lines[lines.IndexOf(existing)] = existing with { Quantity = Math.Min(20, quantity) };
        Save(lines);
    }

    public void Remove(int variantId)
    {
        var lines = GetLines();
        lines.RemoveAll(l => l.VariantId == variantId);
        Save(lines);
    }

    public void Clear() => Session.Remove(Key);

    private void Save(List<CartLine> lines) =>
        Session.SetString(Key, JsonSerializer.Serialize(lines));
}