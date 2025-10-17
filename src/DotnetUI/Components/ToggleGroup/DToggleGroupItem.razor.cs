using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

/// <summary>
/// Represents an individual toggle group item.
/// </summary>
public partial class DToggleGroupItem : DComponent, IDisposable
{
    /// <summary>
    /// Gets or sets the cascading context for the toggle group, managing the state and behavior of the group.
    /// </summary>
    [CascadingParameter]
    private DToggleGroupContext? Context { get; set; }

    /// <summary>
    /// Gets or sets the visual variant of the toggle group item.
    /// </summary>
    [Parameter]
    public DToggleVariant Variant { get; set; }

    /// <summary>
    /// Gets or sets the size variant of the toggle group item.
    /// </summary>
    [Parameter]
    public DToggleSizeVariant SizeVariant { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the toggle group item is in the "on" state.
    /// </summary>
    [Parameter]
    public bool Toggled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the toggle group item is disabled.
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the value associated with the toggle group item. This value is required.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public required string Value { get; set; }

    /// <summary>
    /// Gets or sets the callback to be invoked when the toggle state changes.
    /// </summary>
    [Parameter]
    public EventCallback<bool> OnToggled { get; set; }

    /// <summary>
    /// Tracks the previous toggled state to determine if the component should re-render.
    /// </summary>
    private bool _prevToggled;

    /// <summary>
    /// Tracks the previous disabled state to determine if the component should re-render.
    /// </summary>
    private bool _prevDisabled;

    /// <summary>
    /// Gets the CSS class for the toggle group item based on its variant, applying appropriate styles.
    /// </summary>
    private ElementClass VariantClass =>
        ElementClass.Create()
            .Add("inline-flex items-center justify-center gap-2 rounded-md text-sm font-medium hover:bg-muted hover:text-muted-foreground disabled:pointer-events-none disabled:opacity-50 data-[state=on]:bg-accent data-[state=on]:text-accent-foreground [&_svg]:pointer-events-none [&_svg:not([class*='size-'])]:size-4 [&_svg]:shrink-0 focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] outline-none transition-[color,box-shadow] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive whitespace-nowrap")
            .Add("bg-transparent", Variant is DToggleVariant.Default)
            .Add("border border-input bg-transparent shadow-xs hover:bg-accent hover:text-accent-foreground", Variant is DToggleVariant.Outline);

    /// <summary>
    /// Gets the CSS class for the toggle group item based on its size variant, applying appropriate styles.
    /// </summary>
    private ElementClass SizeVariantClass =>
        ElementClass.Create()
            .Add("h-9 px-2 min-w-9", SizeVariant is DToggleSizeVariant.Default)
            .Add("h-8 px-1.5 min-w-8", SizeVariant is DToggleSizeVariant.Small)
            .Add("h-10 px-2.5 min-w-10", SizeVariant is DToggleSizeVariant.Large);

    /// <summary>
    /// Sets the parameters for the component, applying defaults from the context if available.
    /// </summary>
    /// <param name="parameters">The parameters to set.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public override async Task SetParametersAsync(ParameterView parameters)
    {
        await base.SetParametersAsync(parameters);

        if (Context is not null)
        {
            Variant = parameters.GetValueOrDefault(nameof(Variant), Context.Root.Variant);
            SizeVariant = parameters.GetValueOrDefault(nameof(SizeVariant), Context.Root.SizeVariant);
            Toggled = parameters.GetValueOrDefault(nameof(Toggled), Context.Root.SelectedItems.Contains(Value));
            Disabled = parameters.GetValueOrDefault(nameof(Disabled), Context.Root.DisabledItems.Contains(Value) || Context.Root.Disabled);
        }
    }

    /// <summary>
    /// Called when the component is initialized. Ensures the item is registered in the context and validates required parameters.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the component is not used within a toggle group.</exception>
    /// <exception cref="ArgumentException">Thrown if the required Value parameter is not set.</exception>
    protected override Task OnInitializedAsync()
    {
        if (Context is null)
            throw new InvalidOperationException($"{nameof(DToggleGroupItem)} must be used within a {nameof(DToggleGroup)} component.");

        if (string.IsNullOrEmpty(Value))
            throw new ArgumentException($"{nameof(Value)} is required for {nameof(DToggleGroupItem)}.");

        return Context.RegisterItem(this);
    }

    /// <summary>
    /// Determines whether the component should re-render based on changes to the toggled or disabled state.
    /// </summary>
    /// <returns>True if the component should re-render; otherwise, false.</returns>
    protected override bool ShouldRender()
    {
        return _prevToggled != Toggled || _prevDisabled != Disabled;
    }

    /// <summary>
    /// Called after the component has rendered. Updates the previous state values.
    /// </summary>
    /// <param name="firstRender">True if this is the first render; otherwise, false.</param>
    protected override void OnAfterRender(bool firstRender)
    {
        _prevToggled = Toggled;
        _prevDisabled = Disabled;
    }

    /// <summary>
    /// Sets the toggled state of the item and invokes the OnToggled callback if set.
    /// </summary>
    /// <param name="toggled">The new toggled state.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    internal Task SetToggledAsync(bool toggled)
    {
        if (Disabled)
            return Task.CompletedTask;

        Toggled = toggled;
        StateHasChanged();

        return OnToggled.HasDelegate ? OnToggled.InvokeAsync(toggled) : Task.CompletedTask;
    }

    /// <summary>
    /// Toggles the selected state of the item, interacting with the context to update the group state.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private Task ToggleSelectedAsync()
    {
        if (Disabled || Context is null)
            return Task.CompletedTask;

        return Toggled ? Context.DeselectItemAsync(this) : Context.SelectItemAsync(this);
    }

    /// <summary>
    /// Disposes of the component, unregistering it from the context.
    /// </summary>
    public void Dispose()
    {
        Context?.UnregisterItem(this);
        GC.SuppressFinalize(this);
    }
}
