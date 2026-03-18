namespace Inventory.Domain.Common.Constants;

public static class ProductTypeCode
{
    public const string Raw = "RAW";
    public const string Equipment = "EQP";
    public const string Packaging = "PKG";

    public static readonly string[] AllowedTypes = { Raw, Equipment, Packaging };

    public static bool IsValid(string? type)
    {
        if (string.IsNullOrWhiteSpace(type)) return false;
        return AllowedTypes.Contains(type.Trim().ToUpper());
    }
}
