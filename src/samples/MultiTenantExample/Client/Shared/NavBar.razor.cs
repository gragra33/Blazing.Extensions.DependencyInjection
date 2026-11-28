using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace MultiTenantExample.Client.Shared;

/// <summary>
/// Navigation bar component with responsive menu
/// </summary>
public partial class NavBar : ComponentBase, IDisposable
{
    [Inject] protected IJSRuntime JSRuntime { get; set; } = null!;

    private bool isMenuOpen;
    private DotNetObjectReference<NavBar>? dotNetRef;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            dotNetRef = DotNetObjectReference.Create(this);
            await JSRuntime.TryInvokeVoidAsync("registerNavBarEvents", dotNetRef);
            await JSRuntime.TryInvokeVoidAsync("reinitializeIcons");
        }
    }

    // @onclick handlers: Blazor re-renders after an event handler runs, so these only change state.
    private void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
    }

    private void CloseMenu()
    {
        isMenuOpen = false;
    }

    // Calls from JavaScript are outside Blazor's event handling, so they must request the render themselves.
    private void CloseMenuFromJavaScript()
    {
        if (isMenuOpen)
        {
            isMenuOpen = false;
            StateHasChanged();
        }
    }

    [JSInvokable]
    public void OnOutsideClick()
    {
        CloseMenuFromJavaScript();
    }

    [JSInvokable]
    public void OnEscapeKey()
    {
        CloseMenuFromJavaScript();
    }

    [JSInvokable]
    public void OnWindowResize(int width)
    {
        if (width > 991)
        {
            CloseMenuFromJavaScript();
        }
    }

    public void Dispose()
    {
        dotNetRef?.Dispose();
    }
}
