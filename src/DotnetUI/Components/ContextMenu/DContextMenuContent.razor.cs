using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DContextMenuContentBase : ComponentBase, IAsyncDisposable
{
    [CascadingParameter] public DContextMenuBase? ContextMenu { get; set; }
    [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Class { get; set; }

    protected ElementReference ContentElement;
    private DotNetObjectReference<ClickOutsideHandler>? _dotNetHelper;
    private IJSObjectReference? _clickOutsideListener;
    private ClickOutsideInterop? _clickOutsideInterop;

    protected string ComputedClass => VariantUtility.Cn(
        "z-50 min-w-[8rem] overflow-hidden rounded-md border bg-popover p-1 text-popover-foreground shadow-md",
        "animate-in fade-in-80",
        "fixed",
        Class
    );

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _clickOutsideInterop = new ClickOutsideInterop(JSRuntime);
        }

        if (ContextMenu?.Open == true && _clickOutsideListener == null)
        {
            _dotNetHelper = DotNetObjectReference.Create(new ClickOutsideHandler(HandleClickOutside));
            _clickOutsideListener = await _clickOutsideInterop!.AddClickOutsideListener(
                _dotNetHelper,
                ContentElement,
                null
            );
        }
        else if (ContextMenu?.Open == false && _clickOutsideListener != null)
        {
            await RemoveClickOutsideListener();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    private async Task HandleClickOutside()
    {
        if (ContextMenu != null)
        {
            await ContextMenu.SetOpen(false);
            await RemoveClickOutsideListener();
        }
    }

    private async Task RemoveClickOutsideListener()
    {
        if (_clickOutsideListener != null && _clickOutsideInterop != null)
        {
            await _clickOutsideInterop.RemoveClickOutsideListener(_clickOutsideListener);
            _clickOutsideListener = null;
        }

        _dotNetHelper?.Dispose();
        _dotNetHelper = null;
    }

    public async ValueTask DisposeAsync()
    {
        await RemoveClickOutsideListener();

        if (_clickOutsideInterop != null)
        {
            await _clickOutsideInterop.DisposeAsync();
        }
    }
}
