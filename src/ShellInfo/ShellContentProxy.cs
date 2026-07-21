using System.Runtime.CompilerServices;
using Nalu.Interfaces;
using Nalu.Internals;

namespace Nalu.ShellInfo;

#pragma warning disable CS8618

internal class ShellContentProxy(ShellContent content, IShellSectionProxy parent) : IShellContentProxy
{
    // ShellContent.ContentCache is internal; use an UnsafeAccessor (AOT-friendly) to invoke its setter
    // so the cached Page is released when the content is destroyed.
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ContentCache")]
    private static extern void SetContentCache(ShellContent content, Page? value);

    public ShellContent Content => content;
    public string SegmentName => content.Route;
    public bool HasGuard => Page is { } page && NavigationHelper.GetLifecycleTarget(page) is ILeavingGuard;
    public IShellSectionProxy Parent { get; } = parent;
    public Page? Page => ((IShellContentController)content).Page;
    public Page GetOrCreateContent() => ((IShellContentController)content).GetOrCreateContent();

    public void DestroyContent()
    {
        if (Page is not { } page)
        {
            return;
        }

        PageNavigationContext.Dispose(page);
        SetContentCache(content, null);
    }
}