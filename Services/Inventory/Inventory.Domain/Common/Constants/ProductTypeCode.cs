namespace Inventory.Domain.Common.Constants;

public static class ProductTypeCode
{
    public const string Raw = "Nguyên Liệu Thô";
    public const string Equipment = "Thiết Bị";
    public const string Packaging = "Bao Bì";

    public static readonly string[] AllowedTypes = { Raw, Equipment, Packaging };

    public static bool IsValid(string? type)
    {
        if (string.IsNullOrWhiteSpace(type)) return false;
        return AllowedTypes.Any(t => t.Equals(type.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
