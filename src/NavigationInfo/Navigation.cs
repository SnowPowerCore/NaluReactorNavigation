using System.Collections;
using System.ComponentModel;
using Nalu.Interfaces;
using Nalu.Internals;
using Nalu.ShellInfo;
using Component = MauiReactor.Component;
using Page = Microsoft.Maui.Controls.Page;
using Shell = Microsoft.Maui.Controls.Shell;
using ShellContent = Microsoft.Maui.Controls.ShellContent;

namespace Nalu.NavigationInfo;

#pragma warning disable CA1067
#pragma warning disable IDE0290

/// <summary>
/// Represents a navigation request.
/// </summary>
public abstract class Navigation : BindableObject, IList<INavigationSegment>, INavigationInfo
{
    /// <summary>
    /// Gets or sets the page model to be used for the current <see cref="ShellContent" />.
    /// </summary>
    public static readonly BindableProperty PageTypeProperty = BindableProperty.CreateAttached(
        "PageType",
        typeof(Type),
        typeof(Navigation),
        null,
        propertyChanged: PageModelPropertyChanged
    );

    /// <summary>
    /// Gets the page model to be used for the current <see cref="ShellContent" />.
    /// </summary>
    /// <param name="bindable">The <see cref="ShellContent" />.</param>
    [TypeConverter(typeof(TypeTypeConverter))]
    public static Type? GetPageType(BindableObject bindable) => (Type?)bindable.GetValue(PageTypeProperty);

    /// <summary>
    /// Sets the page model to be used for the current <see cref="ShellContent" />.
    /// </summary>
    /// <param name="bindable">The <see cref="ShellContent" />.</param>
    /// <param name="value">Type of the page model.</param>
    [TypeConverter(typeof(TypeTypeConverter))]
    public static void SetPageType(BindableObject bindable, Type? value)
    {
        if (value is null)
        {
            bindable.SetValue(PageTypeProperty, null);
            return;
        }

        // Accept both MAUI Page subclasses (legacy) and MauiReactor Component subclasses.
        if (!value.IsSubclassOf(typeof(Page)) && !value.IsSubclassOf(typeof(Component)))
        {
            throw new InvalidOperationException("PageType must be a type that inherits from Page or MauiReactor Component.");
        }

        bindable.SetValue(PageTypeProperty, value);
    }

    /// <summary>
    /// Defines the intent property.
    /// </summary>
    public static readonly BindableProperty IntentProperty = BindableProperty.Create(
        nameof(Intent),
        typeof(object),
        typeof(NavigationSegment)
    );

    /// <summary>
    /// Creates a fluent <see cref="RelativeNavigation" /> builder.
    /// </summary>
    /// <param name="behavior">Applies a specific behavior to this navigation instead of using the default one.</param>
    public static IRelativeNavigationInitialBuilder Relative(NavigationBehavior? behavior = null)
        => new RelativeNavigation(behavior);

    /// <summary>
    /// Creates a fluent <see cref="AbsoluteNavigation" /> builder.
    /// </summary>
    /// <param name="behavior">Applies a specific behavior to this navigation instead of using the default one.</param>
    public static IAbsoluteNavigationInitialBuilder Absolute(NavigationBehavior? behavior = null)
        => new AbsoluteNavigation(behavior);

    private readonly List<INavigationSegment> _list = new(4);

    /// <inheritdoc />
    public NavigationBehavior? Behavior { get; }

    /// <inheritdoc />
    public bool IsAbsolute { get; }

    /// <inheritdoc />
    public object? Intent
    {
        get => GetValue(IntentProperty);
        set => SetValue(IntentProperty, value);
    }

    /// <inheritdoc />
    public string Path
    {
        get
        {
            var path = string.Join('/', _list);

            return IsAbsolute ? "//" + path : path;
        }
    }

    /// <inheritdoc cref="ICollection{T}.Count" />
    public int Count => _list.Count;

    /// <inheritdoc cref="ICollection{T}.IsReadOnly" />
    public bool IsReadOnly => false;

    /// <summary>
    /// Gets or sets the navigation action at the specific index.
    /// </summary>
    /// <param name="index">The index.</param>
    public INavigationSegment this[int index]
    {
        get => _list[index];
        set => _list[index] = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Navigation" /> class.
    /// </summary>
    /// <param name="isAbsolute">Tells whether this is an absolute navigation.</param>
    /// <param name="behavior">Specifies a custom navigation behavior.</param>
    protected Navigation(bool isAbsolute, NavigationBehavior? behavior)
    {
        IsAbsolute = isAbsolute;
        Behavior = behavior;
    }

    /// <inheritdoc />
    public override string ToString()
    {
        if (Intent == null)
        {
            return Path;
        }

        return $"{Path}?({Intent.GetType().Name})";
    }

    /// <inheritdoc cref="IEnumerable{T}.GetEnumerator" />
    public IEnumerator<INavigationSegment> GetEnumerator() => _list.GetEnumerator();

    /// <inheritdoc cref="IEnumerable.GetEnumerator" />
    IEnumerator IEnumerable.GetEnumerator() => _list.GetEnumerator();

    /// <inheritdoc cref="ICollection{T}.Add" />
    public void Add(INavigationSegment item)
    {
        if (IsAbsolute && item.SegmentName == NavigationPop.PopRoute)
        {
            throw new InvalidOperationException("Cannot add a pop segment to an absolute navigation.");
        }

        if (item.SegmentName == NavigationPop.PopRoute && _list.Count > 0 &&
            _list[^1].SegmentName != NavigationPop.PopRoute)
        {
            throw new InvalidOperationException("Cannot add a pop segment after a non-pop segment.");
        }

        _list.Add(item);
    }

    /// <inheritdoc cref="ICollection{T}.Clear" />
    public void Clear() => _list.Clear();

    /// <inheritdoc cref="ICollection{T}.Contains" />
    public bool Contains(INavigationSegment item) => _list.Contains(item);

    /// <inheritdoc cref="ICollection{T}.CopyTo" />
    public void CopyTo(INavigationSegment[] array, int arrayIndex) => _list.CopyTo(array, arrayIndex);

    /// <inheritdoc cref="ICollection{T}.Remove" />
    public bool Remove(INavigationSegment item) => _list.Remove(item);

    /// <inheritdoc cref="IList{T}.IndexOf" />
    public int IndexOf(INavigationSegment item) => _list.IndexOf(item);

    /// <inheritdoc cref="IList{T}.Insert" />
    public void Insert(int index, INavigationSegment item)
    {
        if (IsAbsolute && item.SegmentName == NavigationPop.PopRoute)
        {
            throw new InvalidOperationException("Cannot add a pop segment to an absolute navigation.");
        }

        if (item.SegmentName == NavigationPop.PopRoute)
        {
            if (index > 0 && _list[index - 1].SegmentName != NavigationPop.PopRoute)
            {
                throw new InvalidOperationException("Cannot add a pop segment after a non-pop segment.");
            }
        }
        else
        {
            if (index < _list.Count && _list[index].SegmentName == NavigationPop.PopRoute)
            {
                throw new InvalidOperationException("Cannot add a segment before a pop segment.");
            }
        }

        _list.Insert(index, item);
    }

    /// <inheritdoc cref="IList{T}.RemoveAt" />
    public void RemoveAt(int index) => _list.RemoveAt(index);

    /// <summary>
    /// Tracks whether we've already hooked the PropertyChanged restorer on a given ShellContent,
    /// so that repeated PageType assignments don't stack up duplicate handlers.
    /// </summary>
    private static readonly BindableProperty ContentTemplateRestorerAttachedProperty = BindableProperty.CreateAttached(
        "ContentTemplateRestorerAttached",
        typeof(bool),
        typeof(Navigation),
        false
    );

    private static void PageModelPropertyChanged(BindableObject bindable, object oldvalue, object newvalue)
    {
        if (bindable is not ShellContent shellContent)
        {
            throw new InvalidOperationException("ShellPage can only be attached to ShellContent");
        }

        if (newvalue is not Type type)
        {
            throw new InvalidOperationException("ShellPage must be a Type.");
        }

        // Accept both legacy page models (INotifyPropertyChanged) and MauiReactor Components.
        if (!typeof(INotifyPropertyChanged).IsAssignableFrom(type) && !type.IsSubclassOf(typeof(Component)))
        {
            throw new InvalidOperationException("ShellPage must be a type that implements INotifyPropertyChanged or a MauiReactor Component.");
        }

        if (shellContent.Route.StartsWith("D_FAULT_", StringComparison.Ordinal))
        {
            shellContent.Route = NavigationSegmentAttribute.GetSegmentName(type);
        }

        ApplyNaluContentTemplate(shellContent, type);

        // MauiReactor's ShellContent.OnUpdate calls NativeControl.ClearValue(ShellContent.ContentTemplateProperty)
        // whenever its own IShellContent.ContentTemplate (a Func<VisualNode>) is null — which is exactly the case
        // when a consumer uses Nalu's PageTypeProperty approach (no MauiReactor RenderContent).
        // On the initial render this is harmless (ClearValue runs before PageTypeProperty's PropertyChanged fires),
        // but on any subsequent Invalidate()/re-render of an ancestor Component, the same OnUpdate sequence runs
        // *after* PageTypeProperty has already been set to the same value — so the PropertyChanged callback does
        // NOT re-fire, and the cleared ContentTemplate stays null, causing GetOrCreateContent() to throw
        // "No Content found for ShellContent" the next time the Shell needs to materialize the page
        // (e.g. on the next navigation). We re-apply the template defensively here.
        if (!(bool)shellContent.GetValue(ContentTemplateRestorerAttachedProperty))
        {
            shellContent.SetValue(ContentTemplateRestorerAttachedProperty, true);
            shellContent.PropertyChanged += ShellContent_PropertyChanged_RestoreContentTemplate;
        }
    }

    private static void ShellContent_PropertyChanged_RestoreContentTemplate(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not ShellContent shellContent)
        {
            return;
        }

        if (e.PropertyName != ShellContent.ContentTemplateProperty.PropertyName)
        {
            return;
        }

        // Only restore when the template has been cleared externally (e.g. by MauiReactor.OnUpdate).
        // When it's set by us, the handler is a no-op, so there is no re-entrancy loop.
        if (shellContent.ContentTemplate is not null)
        {
            return;
        }

        // PageTypeProperty is still set on the ShellContent (we never clear it),
        // so we can recover the type to rebuild the DataTemplate.
        var pageType = GetPageType(shellContent);
        if (pageType is null)
        {
            return;
        }

        ApplyNaluContentTemplate(shellContent, pageType);
    }

    private static void ApplyNaluContentTemplate(ShellContent shellContent, Type type)
    {
#pragma warning disable IDE0053
        shellContent.ContentTemplate = new DataTemplate(() =>
#pragma warning restore IDE0053
        {
            var shell = shellContent.Parent?.Parent?.Parent as Shell ??
                        throw new InvalidOperationException("Cannot create ShellContent Page while detached from a Shell.");

            // Try to get the NavigationService from the Shell registry first (set by NaluShell or NavigationHost).
            // If not yet registered (timing: Shell initializing before NavigationHost.OnMounted),
            // fall back to the MAUI application's IServiceProvider.
            var navigationService = ShellNavigationRegistry.GetNavigationService(shell);

            if (navigationService is null)
            {
                var serviceProvider = Application.Current?.Handler?.MauiContext?.Services ??
                                        Component.Services;
                navigationService = serviceProvider?.GetService<INavigationService>() as NavigationService;
            }

            if (navigationService is null)
            {
                throw new InvalidOperationException(
                    "Shell is not configured with Nalu navigation. Ensure NavigationHost or NaluShell is used."
                );
            }

            var serviceProvider2 = navigationService.ServiceProvider;

            var navigationConfiguration = serviceProvider2.GetService<INavigationConfiguration>() ??
                                            throw new InvalidOperationException(
                                                "MauiAppBuilder must be configured with UseNaluNavigation()."
                                            );

            var pageType = NavigationHelper.GetPageType(type, navigationConfiguration);
            var page = navigationService.CreatePage(pageType, null);

            return page;
        });
    }
}