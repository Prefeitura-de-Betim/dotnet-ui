using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DDropdownMenuContentBase : ComponentBase, IAsyncDisposable
{
    [CascadingParameter] public DDropdownMenuBase? DropdownMenu { get; set; }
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

        if (DropdownMenu?.Open == true && _clickOutsideListener == null)
        {
            _dotNetHelper = DotNetObjectReference.Create(new ClickOutsideHandler(HandleClickOutside));
            _clickOutsideListener = await _clickOutsideInterop!.AddClickOutsideListener(
                _dotNetHelper,
                ContentElement,
                null
            );
        }
        else if (DropdownMenu?.Open == false && _clickOutsideListener != null)
        {
            await RemoveClickOutsideListener();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    private async Task HandleClickOutside()
    {
        if (DropdownMenu != null)
        {
            await DropdownMenu.SetOpen(false);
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
