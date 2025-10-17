using TailwindMerge;

namespace DotnetUI.Utilities;

public static class VariantUtility
{
    private static readonly TwMerge TwMerge = new();

    public static string Merge(params string[] classes)
    {
        return TwMerge.Merge(classes);
    }

    public static string Cn(params string?[] classes)
    {
        var validClasses = classes.Where(c => !string.IsNullOrWhiteSpace(c)).ToArray();
        return TwMerge.Merge(validClasses!);
    }
}
