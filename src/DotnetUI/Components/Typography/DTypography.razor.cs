using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DTypography : DComponent
{
    [Parameter] public DTypographyVariant Variant { get; set; } = DTypographyVariant.P;

    private string GetVariantClass() => Variant switch
    {
        DTypographyVariant.H1 => "scroll-m-20 text-4xl font-extrabold tracking-tight lg:text-5xl",
        DTypographyVariant.H2 => "scroll-m-20 border-b pb-2 text-3xl font-semibold tracking-tight first:mt-0",
        DTypographyVariant.H3 => "scroll-m-20 text-2xl font-semibold tracking-tight",
        DTypographyVariant.H4 => "scroll-m-20 text-xl font-semibold tracking-tight",
        DTypographyVariant.P => "leading-7 [&:not(:first-child)]:mt-6",
        DTypographyVariant.Blockquote => "mt-6 border-l-2 pl-6 italic",
        DTypographyVariant.InlineCode => "relative rounded bg-muted px-[0.3rem] py-[0.2rem] font-mono text-sm font-semibold",
        DTypographyVariant.Lead => "text-xl text-muted-foreground",
        DTypographyVariant.Large => "text-lg font-semibold",
        DTypographyVariant.Small => "text-sm font-medium leading-none",
        DTypographyVariant.Muted => "text-sm text-muted-foreground",
        _ => "leading-7 [&:not(:first-child)]:mt-6"
    };

    private string GetElementClass() => TwMerge.Merge(GetVariantClass(), Class);
}
