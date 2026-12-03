namespace IalsPizza.Domain.Utilities;

internal static class StringExtensions
{
    internal static string Capitalize(this string? str)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            return string.Empty;
        }

        var trimmed = str.Trim();

        return char.ToUpper(trimmed[0]) + trimmed[1..].ToLower();
    }
}
