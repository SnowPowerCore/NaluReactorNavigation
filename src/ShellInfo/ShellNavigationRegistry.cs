using Nalu.Internals;
using Shell = Microsoft.Maui.Controls.Shell;

namespace Nalu.ShellInfo;

/// <summary>
/// Provides an attached property that links a <see cref="Shell" /> to the
/// <see cref="NavigationService" /> that manages it. This decouples root page creation
/// (via ShellContent DataTemplate) from the concrete Shell type (NaluShell or plain Shell).
/// </summary>
internal static class ShellNavigationRegistry
{
    private static readonly BindableProperty _navigationServiceProperty = BindableProperty.CreateAttached(
        "NavigationService",
        typeof(NavigationService),
        typeof(ShellNavigationRegistry),
        null
    );

    /// <summary>
    /// Associates the <paramref name="service" /> with the given <paramref name="shell" />.
    /// </summary>
    public static void SetNavigationService(Shell shell, NavigationService? service)
        => shell.SetValue(_navigationServiceProperty, service);

    /// <summary>
    /// Retrieves the <see cref="NavigationService" /> associated with the given <paramref name="shell" />,
    /// or null if none has been registered.
    /// </summary>
    public static NavigationService? GetNavigationService(Shell shell)
        => (NavigationService?)shell.GetValue(_navigationServiceProperty);
}