using Nalu.NavigationInfo;

namespace Nalu.ShellInfo;

/// <summary>
/// An <see cref="IShellNavigationCallback" /> that wraps a plain <see cref="Shell" /> (not a <see cref="NaluShell" />).
/// Used by the <see cref="NavigationHost" /> MauiReactor component to attach the Nalu navigation engine
/// to a Shell created declaratively via MauiReactor's Shell visual node.
/// </summary>
internal sealed class PlainShellCallback : IShellNavigationCallback
{
    private readonly Shell _shell;

    public Shell Shell => _shell;

    public PlainShellCallback(Shell shell)
    {
        _shell = shell;
    }

    /// <inheritdoc />
    public bool ProposeNavigation(INavigationInfo navigation) => true;

    /// <inheritdoc />
    public void SendNavigationLifecycleEvent(NavigationLifecycleEventArgs args)
    {
        // For plain Shells, lifecycle events are not forwarded to a NaluShell-derived host.
        // Consumers can subscribe to INavigationService lifecycle events if needed.
    }
}