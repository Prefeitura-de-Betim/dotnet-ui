using Microsoft.JSInterop;

namespace DotnetUI.Utilities;

/// <summary>
/// JavaScript interop for detecting clicks outside of elements
/// </summary>
public class ClickOutsideInterop : IAsyncDisposable
{
    private readonly Lazy<Task<IJSObjectReference>> _moduleTask;

    public ClickOutsideInterop(IJSRuntime jsRuntime)
    {
        _moduleTask = new(() => jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./_content/DotnetUI/js/clickOutside.js").AsTask());
    }

    public async ValueTask<IJSObjectReference> AddClickOutsideListener(
        DotNetObjectReference<ClickOutsideHandler> dotNetHelper,
        object elementRef,
        object? excludeElementRef = null)
    {
        var module = await _moduleTask.Value;
        return await module.InvokeAsync<IJSObjectReference>(
            "addClickOutsideListener",
            dotNetHelper,
            elementRef,
            excludeElementRef);
    }

    public async ValueTask RemoveClickOutsideListener(IJSObjectReference listenerRef)
    {
        try
        {
            await listenerRef.InvokeVoidAsync("remove");
            await listenerRef.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // Circuit disconnected, nothing to clean up
        }
        catch (ObjectDisposedException)
        {
            // Object already disposed, nothing to clean up
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_moduleTask.IsValueCreated)
        {
            try
            {
                var module = await _moduleTask.Value;
                await module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Circuit disconnected, nothing to clean up
            }
            catch (ObjectDisposedException)
            {
                // Object already disposed, nothing to clean up
            }
        }
    }
}

/// <summary>
/// Handler for click outside events
/// </summary>
public class ClickOutsideHandler
{
    private readonly Func<Task> _onClickOutside;

    public ClickOutsideHandler(Func<Task> onClickOutside)
    {
        _onClickOutside = onClickOutside;
    }

    [JSInvokable]
    public async Task NotifyClickOutside()
    {
        await _onClickOutside.Invoke();
    }
}
