namespace Inventory.Domain.Common.Constants;

public static class CategoryCode
{
    private static readonly Dictionary<string, string> NameToCode = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Thịt & Gia cầm", "MEA" },
        { "Hải sản", "SEA" },
        { "Rau củ quả", "VEG" },
        { "Gia vị & Sốt", "SPI" },
        { "Đồ uống", "BEV" },
        { "Bánh & Đồ ngọt", "BAK" },
        { "Vật tư vệ sinh", "CLN" },
        { "Đồ dùng một lần", "DIS" },
        { "Công cụ dụng cụ", "EQU" }
    };

    public static string? GetCode(string? categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName)) return null;
        return NameToCode.TryGetValue(categoryName.Trim(), out var code) ? code : null;
    }

    public static bool IsSupported(string? categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName)) return false;
        return NameToCode.ContainsKey(categoryName.Trim());
    }
}
