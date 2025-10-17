using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

/// <summary>
/// Represents a group of toggle components.
/// </summary>
public partial class DToggleGroup : DComponent
{
    private readonly DToggleGroupContext _context;

    /// <summary>
    /// Gets or sets the visual variant of the toggle group.
    /// </summary>
    [Parameter]
    public DToggleVariant Variant { get; set; } = DToggleVariant.Default;

    /// <summary>
    /// Gets or sets the size variant of the toggle group.
    /// </summary>
    [Parameter]
    public DToggleSizeVariant SizeVariant { get; set; } = DToggleSizeVariant.Default;

    /// <summary>
    /// Gets or sets the selection mode for the toggle group, determining whether single or multiple items can be selected.
    /// </summary>
    [Parameter]
    public DSelectionMode SelectionMode { get; set; } = DSelectionMode.Single;

    /// <summary>
    /// Gets or sets a value indicating whether the toggle group is disabled.
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the set of selected items in the toggle group.
    /// </summary>
    [Parameter]
    public HashSet<string> SelectedItems { get; set; } = [];

    /// <summary>
    /// Gets or sets the set of disabled items in the toggle group.
    /// </summary>
    [Parameter]
    public HashSet<string> DisabledItems { get; set; } = [];

    /// <summary>
    /// Gets or sets the callback to be invoked when the selection changes in the toggle group.
    /// </summary>
    [Parameter]
    public EventCallback<IReadOnlyList<string>> OnSelectionChanged { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DToggleGroup"/> class.
    /// </summary>
    public DToggleGroup()
    {
        _context = new DToggleGroupContext(this);
    }

    /// <summary>
    /// Called when the component is initialized. Ensures that only one item is selected if the selection mode is set to single.
    /// </summary>
    protected override void OnInitialized()
    {
        if (SelectionMode is DSelectionMode.Single && SelectedItems.Count > 1)
        {
            var firstSelected = SelectedItems.First();
            SelectedItems.Clear();
            SelectedItems.Add(firstSelected);
        }
    }
}
