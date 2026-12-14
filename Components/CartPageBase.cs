using Microsoft.AspNetCore.Components;
using YikiYikiGang.Services;

namespace YikiYikiGang.Components;

// Base class for pages that show cart data and must refresh when it changes.
public abstract class CartPageBase : ComponentBase, IDisposable
{
    [Inject] protected CartService Cart { get; set; } = default!;
    protected override void OnInitialized() => Cart.Changed += Refresh;
    private void Refresh() => InvokeAsync(StateHasChanged);
    public void Dispose() => Cart.Changed -= Refresh;
}
