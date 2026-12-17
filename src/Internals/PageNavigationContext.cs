using System.Collections.Concurrent;
using MauiReactor;
using Page = Microsoft.Maui.Controls.Page;

namespace Nalu.Internals;

internal sealed class PageNavigationContext : IDisposable
{
    /// <summary>
    /// Tracks every live component-backed <see cref="TemplateHost" /> created by Nalu so that hot
    /// reload can invalidate them on demand. The key is the host (held strongly to prevent
    /// premature GC while the page is alive); the value is a weak reference to the component.
    /// </summary>
    /// <remarks>
    /// MauiReactor's <c>TemplateHost</c> does not subscribe to its internal
    /// <c>HotReloadTypeLoader.AssemblyChangedEvent</c> (unlike <c>PageHost&lt;T&gt;</c>,
    /// <c>ReactorApplicationHost</c> and <c>ComponentHostNode</c>), so Nalu maintains this registry
    /// so a <c>MetadataUpdateHandler</c> in the app can invalidate Nalu-hosted pages.
    /// </remarks>
    private static readonly ConcurrentDictionary<TemplateHost, WeakReference<Component?>> _liveHosts = new();

    private TemplateHost? _componentHost;
    private readonly WeakReference<Component?> _componentRef = new(null);
    private readonly Type? _componentType;
    private IServiceScope? _serviceScope;

    public PageNavigationContext(IServiceScope serviceScope)
    {
        _serviceScope = serviceScope;
    }

    public PageNavigationContext(IServiceScope serviceScope, Component? component, TemplateHost? componentHost)
    {
        _serviceScope = serviceScope;
        _componentRef.SetTarget(component);
        _componentType = component?.GetType();
        _componentHost = componentHost;

        if (componentHost is not null)
        {
            _liveHosts[componentHost] = new WeakReference<Component?>(component);
        }
    }

    public IServiceScope ServiceScope => _serviceScope ?? throw new ObjectDisposedException(nameof(PageNavigationContext));

    /// <summary>
    /// The MauiReactor <see cref="Component" /> rendered inside the page (when the page is component-backed).
    /// Held as a weak reference — the <see cref="TemplateHost" /> keeps the component alive.
    /// </summary>
    public Component? Component
    {
        get
        {
            if (_componentRef.TryGetTarget(out var component))
            {
                return component;
            }

            // Fallback: retrieve from the TemplateHost's Root (public property).
            if (_componentHost is { Root: Component rootComponent })
            {
                _componentRef.SetTarget(rootComponent);
                return rootComponent;
            }

            return null;
        }
    }

    /// <summary>
    /// The type of the <see cref="Component" /> backing the page, or the page type itself for legacy pages.
    /// Used to derive navigation segment names (the native page type is a generic container for components).
    /// </summary>
    public Type? ComponentType => _componentType ?? Component?.GetType();

    /// <summary>
    /// The navigation segment name associated with the page.
    /// </summary>
    public string? SegmentName { get; set; }

    public bool Entered { get; set; }
    public bool Appeared { get; set; }
    public IAwaitableIntentController? AwaitableIntentController { get; set; }

    private static readonly BindableProperty _navigationContextProperty = BindableProperty.CreateAttached(
        "PageNavigationContext",
        typeof(PageNavigationContext),
        typeof(PageNavigationContext),
        null
    );

    public static PageNavigationContext Get(Page page)
    {
        var pageNavigationContext = (PageNavigationContext)page.GetValue(_navigationContextProperty);
#pragma warning disable IDE0270
        if (pageNavigationContext is null)
#pragma warning restore IDE0270
        {
            throw new InvalidOperationException("Cannot navigate to a page not created by Nalu navigation.");
        }

        return pageNavigationContext;
    }

    public static bool HasNavigationContext(Page page) => page.GetValue(_navigationContextProperty) is not null;

    public static void Set(Page page, PageNavigationContext? context) => page.SetValue(_navigationContextProperty, context);

    public static void Dispose(Page page)
    {
        var context = Get(page);
        context.Dispose();
        Set(page, null);
    }

    public void Dispose()
    {
        AwaitableIntentController?.Complete();

        // Stop the MauiReactor component host so it unmounts the component tree
        // and releases its layout-cycle subscriptions.
        if (_componentHost is { } host)
        {
            host.Stop();

            // Clear the TemplateHost's internal _root field so the (potentially large)
            // component tree becomes independently unreachable and can be collected by
            // the GC in Gen 0/1, rather than staying alive until the TemplateHost itself
            // reaches Gen 2.
            TemplateHostAccessors.GetRoot(host) = null;

            // Remove from the hot-reload live-host registry.
            _liveHosts.TryRemove(host, out _);
        }
        _componentHost = null;

        _serviceScope?.Dispose();
        _serviceScope = null;
    }

    /// <summary>
    /// Returns a snapshot of every live component-backed <see cref="TemplateHost" /> for hot reload.
    /// </summary>
    internal static IReadOnlyCollection<TemplateHost> GetLiveHosts()
        => _liveHosts.Keys.ToArray();
}