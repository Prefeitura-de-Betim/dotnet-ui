// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

namespace DotnetUI.Components;

/// <summary>
/// Represents the context for a toggle group.
/// </summary>
internal sealed class DToggleGroupContext
{
    private readonly List<DToggleGroupItem> _items;

    /// <summary>
    /// Gets the root toggle group associated with this context.
    /// </summary>
    public DToggleGroup Root { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DToggleGroupContext"/> class.
    /// </summary>
    /// <param name="root">The root toggle group associated with this context.</param>
    public DToggleGroupContext(DToggleGroup root)
    {
        _items = [];
        Root = root;
    }

    /// <summary>
    /// Registers a toggle group item in the context and updates its state if it is selected.
    /// </summary>
    /// <param name="item">The toggle group item to register.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task RegisterItem(DToggleGroupItem item)
    {
        if (!_items.Contains(item))
        {
            _items.Add(item);

            if (Root.SelectedItems.Contains(item.Value))
                return item.SetToggledAsync(true);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Unregisters a toggle group item from the context.
    /// </summary>
    /// <param name="item">The toggle group item to unregister.</param>
    public void UnregisterItem(DToggleGroupItem item)
    {
        _items.Remove(item);
    }

    /// <summary>
    /// Selects a toggle group item, updating the selection state and invoking the selection change callback if necessary.
    /// </summary>
    /// <param name="item">The toggle group item to select.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SelectItemAsync(DToggleGroupItem item)
    {
        if (item.Disabled)
            return;

        if (Root.SelectionMode is DSelectionMode.Single)
        {
            foreach (var selected in _items.Where(i => i != item && Root.SelectedItems.Contains(i.Value)).ToList())
            {
                Root.SelectedItems.Remove(selected.Value);
                await selected.SetToggledAsync(false);
            }

            if (Root.SelectedItems.Add(item.Value))
                await item.SetToggledAsync(true);
        }
        else
        {
            if (!Root.SelectedItems.Add(item.Value))
            {
                Root.SelectedItems.Remove(item.Value);
                await item.SetToggledAsync(false);
            }
            else
                await item.SetToggledAsync(true);
        }

        if (Root.OnSelectionChanged.HasDelegate)
            await Root.OnSelectionChanged.InvokeAsync(Root.SelectedItems.ToList());
    }

    /// <summary>
    /// Deselects a toggle group item, updating the selection state and invoking the selection change callback if necessary.
    /// </summary>
    /// <param name="item">The toggle group item to deselect.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task DeselectItemAsync(DToggleGroupItem item)
    {
        if (Root.SelectedItems.Contains(item.Value))
        {
            Root.SelectedItems.Remove(item.Value);
            await item.SetToggledAsync(false);

            if (Root.OnSelectionChanged.HasDelegate)
                await Root.OnSelectionChanged.InvokeAsync(Root.SelectedItems.ToList());
        }
    }
}
