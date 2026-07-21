using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Nalu.Interfaces;
using Component = MauiReactor.Component;
using ContentPage = Microsoft.Maui.Controls.ContentPage;

namespace Nalu;

/// <summary>
/// Provides a fluent API for configuring Nalu navigation.
/// </summary>
public class NavigationConfigurator : INavigationConfiguration
{
    // ReSharper disable once InconsistentNaming
    private const DynamicallyAccessedMemberTypes DynamicallyAccessedPageModelMembers =
        DynamicallyAccessedMemberTypes.PublicConstructors |
        DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods;

    private readonly IServiceCollection _services;
    private readonly Type _applicationType;
    private readonly Dictionary<Type, Type> _mapping;

    /// <inheritdoc />
    public ImageSource? MenuImage { get; private set; }

    /// <inheritdoc />
    public ImageSource? BackImage { get; private set; }

    /// <inheritdoc />
    public NavigationIntentBehavior NavigationIntentBehavior { get; private set; }

    /// <inheritdoc />
    public IReadOnlyDictionary<Type, Type> Mapping => _mapping;

    /// <inheritdoc />
    public NavigationLeakDetectorState LeakDetectorState { get; private set; } = NavigationLeakDetectorState.EnabledWithDebugger;

    internal NavigationConfigurator(IServiceCollection services, Type applicationType)
    {
        _mapping = [];
        _applicationType = applicationType;
        _services = services.AddSingleton<INavigationConfiguration>(this);
    }

    /// <summary>
    /// Sets the navigation leak detector state.
    /// </summary>
    /// <param name="state">Whether the leak detector should be enabled or not.</param>
    public NavigationConfigurator WithLeakDetectorState(NavigationLeakDetectorState state)
    {
        LeakDetectorState = state;

        return this;
    }

    /// <summary>
    /// Sets back navigation image.
    /// </summary>
    /// <param name="imageSource">Image to use for back navigation button.</param>
    public NavigationConfigurator WithBackImage(ImageSource imageSource)
    {
        BackImage = imageSource;

        return this;
    }

    /// <summary>
    /// Sets back navigation image.
    /// </summary>
    /// <param name="imageSource">Image to use for the back navigation button.</param>
    public NavigationConfigurator WithMenuImage(ImageSource imageSource)
    {
        MenuImage = imageSource;

        return this;
    }

    /// <summary>
    /// Defines how lifecycle events should be handled when intent is detected.
    /// </summary>
    /// <param name="behavior">The behavior to use.</param>
    public NavigationConfigurator WithNavigationIntentBehavior(NavigationIntentBehavior behavior)
    {
        NavigationIntentBehavior = behavior;

        return this;
    }

    /// <summary>
    /// Registers <typeparamref name="TPage" /> as the view for <typeparamref name="TPageModel" />.
    /// Adds <typeparamref name="TPage" /> and <typeparamref name="TPageModel" /> as scoped services.
    /// </summary>
    /// <typeparam name="TPageModel">Type of the page model.</typeparam>
    /// <typeparam name="TPage">Type of the page.</typeparam>
    public NavigationConfigurator AddPage<[DynamicallyAccessedMembers(DynamicallyAccessedPageModelMembers)] TPageModel, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPage>()
        where TPage : ContentPage
        where TPageModel : class, INotifyPropertyChanged
        => AddPage(typeof(TPageModel), typeof(TPage));

    /// <summary>
    /// Registers <typeparamref name="TPage" /> as the view for <typeparamref name="TPageModel" />.
    /// Adds <typeparamref name="TPage" /> and <typeparamref name="TPageModel" /> as scoped services.
    /// </summary>
    /// <typeparam name="TPageModel">Type of the page model.</typeparam>
    /// <typeparam name="TPageModelImplementation">Type of the page model implementation.</typeparam>
    /// <typeparam name="TPage">Type of the page.</typeparam>
    public NavigationConfigurator AddPage<TPageModel, [DynamicallyAccessedMembers(DynamicallyAccessedPageModelMembers)] TPageModelImplementation, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPage>()
        where TPage : ContentPage
        where TPageModel : class, INotifyPropertyChanged
        where TPageModelImplementation : TPageModel
        => AddPage(typeof(TPageModel), typeof(TPageModelImplementation), typeof(TPage));

    /// <summary>
    /// Registers <paramref name="pageType" /> as the view for <paramref name="pageModelType" />.
    /// Adds <paramref name="pageType" /> and <paramref name="pageModelType" /> as scoped services.
    /// </summary>
    /// <param name="pageModelType">Type of the page model.</param>
    /// <param name="pageType">Type of the page.</param>
    public NavigationConfigurator AddPage(
        [DynamicallyAccessedMembers(DynamicallyAccessedPageModelMembers)] Type pageModelType,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type pageType)
    {
        if (_mapping.TryAdd(pageModelType, pageType))
        {
            _services
                .AddScoped(pageModelType)
                .AddScoped(pageType);
        }

        return this;
    }

    /// <summary>
    /// Registers <paramref name="pageType" /> as the view for <paramref name="pageModelType" />.
    /// Adds <paramref name="pageType" /> and <paramref name="pageModelType" /> as scoped services.
    /// </summary>
    /// <param name="pageModelType">Type of the page model interface.</param>
    /// <param name="pageModelImplementationType">Type of the page model implementation.</param>
    /// <param name="pageType">Type of the page.</param>
    public NavigationConfigurator AddPage(
        Type pageModelType,
        [DynamicallyAccessedMembers(DynamicallyAccessedPageModelMembers)] Type pageModelImplementationType,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type pageType
    )
    {
        if (_mapping.TryAdd(pageModelType, pageType))
        {
            _services
                .AddScoped(pageModelType, pageModelImplementationType)
                .AddScoped(pageType);
        }

        return this;
    }

    /// <summary>
    /// Registers a MauiReactor <typeparamref name="TComponent" /> as a navigable page.
    /// The component is both the view and the lifecycle target (it can implement
    /// <see cref="IEnteringAware" />, <see cref="IAppearingAware" />, <see cref="ILeavingGuard" />, etc.).
    /// </summary>
    /// <typeparam name="TComponent">The MauiReactor component type.</typeparam>
    public NavigationConfigurator AddComponent<[DynamicallyAccessedMembers(DynamicallyAccessedPageModelMembers)] TComponent>()
        where TComponent : Component
        => AddComponent(typeof(TComponent));

    /// <summary>
    /// Registers a MauiReactor component type as a navigable page.
    /// </summary>
    /// <param name="componentType">The MauiReactor component type (must subclass <see cref="Component" />).</param>
    public NavigationConfigurator AddComponent(
        [DynamicallyAccessedMembers(DynamicallyAccessedPageModelMembers)] Type componentType)
    {
        if (!componentType.IsSubclassOf(typeof(Component)))
        {
            throw new ArgumentException($"{componentType.FullName} must be a MauiReactor Component.", nameof(componentType));
        }

        if (_mapping.TryAdd(componentType, componentType))
        {
            _services.AddScoped(componentType);
        }

        return this;
    }
}