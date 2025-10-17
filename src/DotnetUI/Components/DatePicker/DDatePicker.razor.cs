using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DDatePickerBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public DateTime? SelectedDate { get; set; }
    [Parameter] public EventCallback<DateTime?> SelectedDateChanged { get; set; }
    [Parameter] public string? Class { get; set; }

    protected bool IsOpen { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "flex h-10 w-full items-center justify-start rounded-md border border-input bg-background px-3 py-2 text-sm",
        "ring-offset-background placeholder:text-muted-foreground",
        "focus:outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2",
        "disabled:cursor-not-allowed disabled:opacity-50",
        Class
    );

    protected void ToggleCalendar()
    {
        IsOpen = !IsOpen;
    }

    protected async Task HandleDateSelected(DateTime? date)
    {
        SelectedDate = date;
        await SelectedDateChanged.InvokeAsync(date);
        IsOpen = false;
    }
}
