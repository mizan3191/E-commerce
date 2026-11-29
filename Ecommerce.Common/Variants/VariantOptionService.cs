using System.Text.Json;
using Ecommerce.Domain.Dtos;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Common.Variants;

public static class VariantOptionService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static string BuildOptionKey(IEnumerable<VariantOptionSnapshot> options) =>
        string.Join("|", options
            .OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"{NormalizeToken(x.Key)}={NormalizeToken(x.Value)}"));

    public static string Serialize(IEnumerable<VariantOptionSnapshot> options) =>
        JsonSerializer.Serialize(options.OrderBy(x => x.Key, StringComparer.Ordinal).ToList(), JsonOptions);

    public static List<VariantOptionSnapshot> Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<VariantOptionSnapshot>>(json, JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static string Format(IEnumerable<VariantOptionSnapshot> options) =>
        string.Join(" · ", options.Select(x => $"{x.Name}: {x.Value}"));

    public static string FormatJson(string? json) => Format(Deserialize(json));

    public static List<VariantOptionSnapshot> FromVariant(ProductVariant variant) => variant.Options
        .OrderBy(x => x.Definition?.SortOrder ?? 0)
        .ThenBy(x => x.Definition?.Name)
        .Select(x => new VariantOptionSnapshot(
            x.Definition?.Key ?? "",
            x.Definition?.Name ?? "",
            x.Value,
            x.ColorHex))
        .Where(x => !string.IsNullOrWhiteSpace(x.Key))
        .ToList();

    public static string NormalizeToken(string value)
    {
        var normalized = new string(value.Trim().ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-')
            .ToArray());

        while (normalized.Contains("--"))
            normalized = normalized.Replace("--", "-");

        return normalized.Trim('-');
    }
}
