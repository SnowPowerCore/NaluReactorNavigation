using MauiReactor;
using Nalu.Interfaces;
using Nalu.Internals;
using Nalu.NavigationInfo;
using Nalu.ShellInfo;
using Shell = Microsoft.Maui.Controls.Shell;

namespace Nalu;

/// <summary>
/// A MauiReactor component that hosts a Nalu navigation-enabled <see cref="Shell" />.
/// Render your Shell structure (FlyoutItems, TabBars, ShellContents) as children,
/// and Nalu will manage navigation, lifecycle hooks, and page disposal automatically.
/// </summary>
/// <remarks>
/// <para>
/// Each <see cref="Microsoft.Maui.Controls.ShellContent" /> should specify its component
/// via <see cref="Navigation.SetPageType" />, e.g.:
/// </para>
/// <code>
/// new NavigationHost(() => Shell(
///     FlyoutItem(
///         ShellContent("Home").Set(Nalu.Navigation.PageTypeProperty, typeof(HomeComponent))
///     )
/// ))
/// </code>
/// </remarks>
public class NavigationHost : Component
{
    private readonly Func<VisualNode> _renderShell;
    private Shell? _shellControl;
    private ShellProxy? _shellProxy;

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationHost" /> class.
    /// </summary>
    /// <param name="renderShell">
    /// A function that renders the Shell visual node (with ShellItems, ShellSections, ShellContents).
    /// The Shell node should use <c>.Assign(out _)</c> or the constructor callback to capture the native control,
    /// or use <see cref="Navigation.SetPageType" /> on ShellContents.
    /// </param>
    public NavigationHost(Func<VisualNode> renderShell)
    {
        _renderShell = renderShell;
    }

    /// <inheritdoc />
    public override VisualNode Render()
    {
        return _renderShell();
    }

    /// <inheritdoc />
    protected override void OnMounted()
    {
        base.OnMounted();

        // Try ContainerPage first, then Shell.Current as a fallback.
        // In MauiReactor's component hierarchy, ContainerPage may not be resolved to the Shell
        // at mount time. Shell.Current reliably returns the active Shell once it's displayed.
        TryAttachNavigation(ContainerPage as Shell);

        if (_shellControl is null)
        {
            // Defer initialization to the next dispatch cycle to ensure the Shell is fully rendered.
            Application.Current?.Dispatcher.Dispatch(() =>
            {
                if (_shellControl is null)
                {
                    TryAttachNavigation(Microsoft.Maui.Controls.Shell.Current);
                }
            });
        }
    }

    /// <inheritdoc />
    protected override void OnWillUnmount()
    {
        if (_shellControl is not default(Shell))
        {
            _shellControl.Navigating -= OnShellNavigating;
        }

        _shellProxy?.Dispose();
        _shellProxy = null;
        base.OnWillUnmount();
    }

    private void TryAttachNavigation(Shell? shell)
    {
        if (shell is null || _shellControl is not null)
        {
            return;
        }

        try
        {
            _shellControl = shell;
            AttachNavigationEngine(shell);
        }
        catch (Exception ex)
        {
            _shellControl = null;
            System.Diagnostics.Debug.WriteLine($"[NavigationHost] Failed to attach navigation engine: {ex}");
        }
    }

    private void AttachNavigationEngine(Shell shell)
    {
        // Resolve the navigation service from the DI container.
        // Try the MAUI app's handler services first, then fall back to MauiReactor's Component.Services.
        var serviceProvider = Application.Current?.Handler?.MauiContext?.Services ?? Services;
        var navigationService = (NavigationService?)serviceProvider.GetService(typeof(INavigationService));
        var configuration = (INavigationConfiguration?)serviceProvider.GetService(typeof(INavigationConfiguration));

        if (navigationService is null)
        {
            throw new InvalidOperationException("INavigationService is not registered. Ensure UseNaluNavigation() is called on the MauiAppBuilder.");
        }

        // Register the NavigationService on the Shell so ShellContent DataTemplates can find it.
        ShellNavigationRegistry.SetNavigationService(shell, navigationService);

        // Create the callback and proxy for the plain Shell.
        var callback = new PlainShellCallback(shell);
        _shellProxy = new ShellProxy(callback);
        _shellProxy.SetNavigationService(navigationService);

        // Subscribe to Shell.Navigating to intercept external navigations (flyout, tabs, back).
        shell.Navigating += OnShellNavigating;

        // Initialize with the first ShellContent's segment name.
        // The root content page may have already been created by the ShellContent DataTemplate;
        // InitializeAsync handles this by calling GetOrCreateContent() which returns the existing page.
        var rootContent = _shellProxy.CurrentItem.CurrentSection.CurrentContent;
        _ = navigationService.InitializeAsync(_shellProxy, rootContent.SegmentName, null);
    }

    private void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        _shellProxy?.HandleExternalNavigation(e);
    }
}