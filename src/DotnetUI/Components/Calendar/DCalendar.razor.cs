using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DCalendarBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public DateTime? SelectedDate { get; set; }
    [Parameter] public EventCallback<DateTime?> SelectedDateChanged { get; set; }
    [Parameter] public string? Class { get; set; }

    protected DateTime CurrentMonth { get; set; } = DateTime.Now;

    protected string ComputedClass => VariantUtility.Cn(
        "p-3 rounded-md border",
        Class
    );

    protected override void OnInitialized()
    {
        if (SelectedDate.HasValue)
        {
            CurrentMonth = new DateTime(SelectedDate.Value.Year, SelectedDate.Value.Month, 1);
        }
    }

    protected void PreviousMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(-1);
    }

    protected void NextMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(1);
    }

    protected async Task SelectDate(DateTime date)
    {
        SelectedDate = date;
        await SelectedDateChanged.InvokeAsync(date);
    }

    protected List<List<DateTime?>> GetCalendarWeeks()
    {
        var weeks = new List<List<DateTime?>>();
        var firstDayOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        var startDate = firstDayOfMonth.AddDays(-(int)firstDayOfMonth.DayOfWeek);

        var currentDate = startDate;
        while (currentDate <= lastDayOfMonth || weeks.Count == 0 || weeks[weeks.Count - 1].Count < 7)
        {
            if (weeks.Count == 0 || weeks[weeks.Count - 1].Count == 7)
            {
                weeks.Add(new List<DateTime?>());
            }

            if (currentDate.Month == CurrentMonth.Month)
            {
                weeks[weeks.Count - 1].Add(currentDate);
            }
            else
            {
                weeks[weeks.Count - 1].Add(null);
            }

            currentDate = currentDate.AddDays(1);
        }

        return weeks;
    }

    protected string GetDayButtonClass(DateTime date)
    {
        var isSelected = SelectedDate.HasValue && date.Date == SelectedDate.Value.Date;
        var isToday = date.Date == DateTime.Today;

        return VariantUtility.Cn(
            "inline-flex h-9 w-9 items-center justify-center rounded-md text-sm font-normal",
            "hover:bg-accent hover:text-accent-foreground",
            "focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring",
            isSelected ? "bg-primary text-primary-foreground hover:bg-primary hover:text-primary-foreground" : "",
            isToday && !isSelected ? "bg-accent text-accent-foreground" : ""
        );
    }
}
