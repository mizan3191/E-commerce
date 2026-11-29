using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DataAccess.Queries;

public static class ProductQueryExtensions
{
    public static IQueryable<Product> IncludeCatalogDetails(this IQueryable<Product> query) => query
        .Include(p => p.Category)
        .ThenInclude(c => c!.Attributes)
        .ThenInclude(a => a.Definition)
        .Include(p => p.Images)
        .Include(p => p.AttributeValues)
        .ThenInclude(a => a.Definition)
        .Include(p => p.Variants)
        .ThenInclude(v => v.Options)
        .ThenInclude(o => o.Definition);
}
