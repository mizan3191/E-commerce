using System.Globalization;

namespace Ecommerce.Web.Services;

public static class Money
{
    public static string Format(decimal value)
    {
        var text = value % 1 == 0
            ? value.ToString("N0", CultureInfo.InvariantCulture)
            : value.ToString("N2", CultureInfo.InvariantCulture);
        return "৳" + text;
    }

    public static string Date(DateTime value) => value.ToLocalTime().ToString("dd MMM yyyy, h:mm tt", CultureInfo.InvariantCulture);
    public static string ShortDate(DateTime value) => value.ToLocalTime().ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
}