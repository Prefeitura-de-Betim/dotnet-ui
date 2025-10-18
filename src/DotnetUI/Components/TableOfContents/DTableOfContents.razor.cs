using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DTableOfContentsBase : DComponent, IAsyncDisposable
{
    [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

    [Parameter] public List<TocItem> Items { get; set; } = new();
    [Parameter] public string? ActiveId { get; set; }

    private IJSObjectReference? _module;
    private DotNetObjectReference<DTableOfContentsBase>? _dotNetRef;

    protected string ComputedClass => VariantUtility.Cn(
        "sticky top-16 -mt-10 h-[calc(100vh-3.5rem)] overflow-hidden pt-6",
        "hidden xl:block",
        Class
    );

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && Items.Any())
        {
            try
            {
                _module = await JSRuntime.InvokeAsync<IJSObjectReference>(
                    "import", "./_content/DotnetUI/js/tableOfContents.js");

                _dotNetRef = DotNetObjectReference.Create(this);

                await _module.InvokeVoidAsync("initTableOfContents", _dotNetRef);
            }
            catch (Exception)
            {
                // Module loading failed, TOC will still work but without scroll tracking
            }
        }
    }

    [JSInvokable]
    public async Task UpdateActiveSection(string id)
    {
        if (ActiveId != id)
        {
            ActiveId = id;
            await InvokeAsync(StateHasChanged);
        }
    }

    protected async Task ScrollToSection(string id)
    {
        if (_module != null)
        {
            await _module.InvokeVoidAsync("scrollToSection", id);
        }
    }

    protected string GetItemClass(int level)
    {
        return level switch
        {
            2 => "mt-0",
            3 => "ml-4",
            _ => ""
        };
    }

    protected string GetLinkClass(string id)
    {
        var isActive = ActiveId == id;
        return VariantUtility.Cn(
            "inline-block no-underline transition-colors hover:text-foreground",
            isActive ? "font-medium text-foreground" : "text-muted-foreground"
        );
    }

    public async ValueTask DisposeAsync()
    {
        if (_module != null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Circuit disconnected
            }
            catch (ObjectDisposedException)
            {
                // Already disposed
            }
        }

        _dotNetRef?.Dispose();
    }
}

public class TocItem
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int Level { get; set; }
    public List<TocItem> Children { get; set; } = new();
}
