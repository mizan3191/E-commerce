using Ecommerce.Common.Configuration;
using Ecommerce.Common.Variants;
using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Dtos;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Ecommerce.DataAccess.Managers;

public class CheckoutManager : ICheckoutManager
{
    private readonly AppDbContext _db;
    private readonly StoreOptions _store;

    public CheckoutManager(AppDbContext db, IOptions<StoreOptions> store)
    {
        _db = db;
        _store = store.Value;
    }

    public decimal ShippingFor(decimal subtotal, string city)
    {
        if (subtotal >= _store.FreeShippingThreshold)
            return 0;
        var insideDhaka = city.Contains("dhaka", StringComparison.OrdinalIgnoreCase);
        return insideDhaka ? _store.InsideDhakaFee : _store.OutsideDhakaFee;
    }

    public async Task<(Order? Order, string? Error)> PlaceOrderAsync(Customer customer, CheckoutForm form, IReadOnlyCollection<CartLine> cartLines)
    {
        if (form.Validate() is { } validationError)
            return (null, validationError);

        if (!Enum.IsDefined(form.PaymentMethod))
            return (null, "Please choose a valid payment method.");

        var lines = cartLines
            .Where(l => l.Quantity > 0)
            .GroupBy(l => l.VariantId)
            .Select(g => new CartLine(g.Key, g.Sum(x => x.Quantity)))
            .ToList();

        if (lines.Count == 0)
            return (null, "Your cart is empty.");

        if (lines.Any(l => l.Quantity > 20))
            return (null, "A maximum of 20 units per item is allowed.");

        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var variantIds = lines.Select(l => l.VariantId).ToList();
            var variants = await _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Product).ThenInclude(p => p!.Images)
                .Include(v => v.Options).ThenInclude(o => o.Definition)
                .Where(v => variantIds.Contains(v.Id))
                .ToListAsync();

            var items = new List<OrderItem>();
            decimal subtotal = 0;

            foreach (var line in lines)
            {
                var variant = variants.FirstOrDefault(v => v.Id == line.VariantId);
                if (variant is null || variant.Product is null || !variant.IsActive || !variant.Product.IsActive)
                    return (null, "One of the items in your cart is no longer available. Please review your cart.");

                if (variant.StockQuantity < line.Quantity)
                {
                    var options = VariantOptionService.Format(VariantOptionService.FromVariant(variant));
                    return (null, $"{variant.Product.Name} ({options}) has only {variant.StockQuantity} left in stock.");
                }

                var updated = await _db.ProductVariants
                    .Where(v => v.Id == variant.Id && v.IsActive && v.Product!.IsActive && v.StockQuantity >= line.Quantity)
                    .ExecuteUpdateAsync(s => s.SetProperty(v => v.StockQuantity, v => v.StockQuantity - line.Quantity));

                if (updated != 1)
                    return (null, "Stock changed while placing your order. Please review your cart and try again.");

                var lineTotal = variant.Price * line.Quantity;
                subtotal += lineTotal;

                items.Add(new OrderItem
                {
                    ProductId = variant.ProductId,
                    VariantId = variant.Id,
                    ProductName = variant.Product.Name,
                    ProductSlug = variant.Product.Slug,
                    VariantOptionsJson = VariantOptionService.Serialize(VariantOptionService.FromVariant(variant)),
                    Sku = variant.Sku,
                    ImageUrl = variant.Product.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault(),
                    UnitPrice = variant.Price,
                    Quantity = line.Quantity,
                    LineTotal = lineTotal
                });
            }

            var shipping = ShippingFor(subtotal, form.City);
            var order = new Order
            {
                CustomerId = customer.Id,
                RecipientName = form.RecipientName.Trim(),
                Phone = form.Phone.Trim(),
                Email = form.Email.Trim(),
                AddressLine = form.AddressLine.Trim(),
                City = form.City.Trim(),
                Area = form.Area.Trim(),
                PostalCode = form.PostalCode?.Trim(),
                CustomerNote = form.Note?.Trim(),
                Subtotal = subtotal,
                ShippingFee = shipping,
                Discount = 0,
                Total = subtotal + shipping,
                PaymentMethod = form.PaymentMethod,
                PaymentStatus = PaymentStatus.Pending,
                Status = OrderStatus.Placed,
                Items = items
            };

            order.History.Add(new OrderStatusHistory
            {
                Status = OrderStatus.Placed,
                Note = "Order placed by the customer.",
                UpdatedBy = customer.FullName
            });

            _db.Orders.Add(order);

            if (form.SaveAddress)
            {
                customer.Phone = form.Phone.Trim();
                customer.AddressLine = form.AddressLine.Trim();
                customer.City = form.City.Trim();
                customer.Area = form.Area.Trim();
                customer.PostalCode = form.PostalCode?.Trim();
            }

            await _db.SaveChangesAsync();

            order.OrderNumber = $"NV-{order.CreatedAt.ToLocalTime():yyMMdd}-{order.Id:D4}";
            _db.PaymentTransactions.Add(new PaymentTransaction
            {
                OrderId = order.Id,
                Provider = order.PaymentMethod,
                Amount = order.Total,
                Status = TransactionStatus.Initiated,
                Reference = order.OrderNumber
            });
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return (order, null);
        }
        catch (DbUpdateException)
        {
            return (null, "The order could not be saved. Please review your cart and try again.");
        }
    }
}
