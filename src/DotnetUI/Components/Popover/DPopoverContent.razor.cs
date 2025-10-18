using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DPopoverContentBase : ComponentBase, IAsyncDisposable
{
    [CascadingParameter] public DPopoverBase? Popover { get; set; }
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
        "z-50 w-72 rounded-md border bg-popover p-4 text-popover-foreground shadow-md outline-none",
        "data-[state=open]:animate-in data-[state=closed]:animate-out",
        "data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0",
        "data-[state=closed]:zoom-out-95 data-[state=open]:zoom-in-95",
        "absolute top-full left-0 mt-2",
        Class
    );

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _clickOutsideInterop = new ClickOutsideInterop(JSRuntime);
        }

        if (Popover?.Open == true && _clickOutsideListener == null)
        {
            _dotNetHelper = DotNetObjectReference.Create(new ClickOutsideHandler(HandleClickOutside));
            _clickOutsideListener = await _clickOutsideInterop!.AddClickOutsideListener(
                _dotNetHelper,
                ContentElement,
                null
            );
        }
        else if (Popover?.Open == false && _clickOutsideListener != null)
        {
            await RemoveClickOutsideListener();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    private async Task HandleClickOutside()
    {
        if (Popover != null)
        {
            await Popover.SetOpen(false);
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
