using Nalu.NavigationInfo;

namespace Nalu.ShellInfo;

/// <summary>
/// Provides Nalu-specific callbacks from a <see cref="Microsoft.Maui.Controls.Shell" />.
/// This abstraction decouples <see cref="ShellProxy" /> from <see cref="NaluShell" />,
/// allowing the navigation engine to work with any Shell instance (e.g. one created by MauiReactor).
/// </summary>
internal interface IShellNavigationCallback
{
    /// <summary>
    /// The underlying MAUI Shell control.
    /// </summary>
    Shell Shell { get; }

    /// <summary>
    /// Proposes a navigation to the host, giving it a chance to cancel.
    /// Corresponds to <see cref="NaluShell.OnNavigating(NaluShellNavigatingEventArgs)" />.
    /// </summary>
    /// <param name="navigation">The navigation being proposed.</param>
    /// <returns>True if the navigation is allowed, false if cancelled.</returns>
    bool ProposeNavigation(INavigationInfo navigation);

    /// <summary>
    /// Forwards a navigation lifecycle event to the host.
    /// </summary>
    void SendNavigationLifecycleEvent(NavigationLifecycleEventArgs args);
}