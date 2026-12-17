using System.Reflection;
using MauiReactor;

// ReSharper disable once CheckNamespace
namespace Nalu;

/// <summary>
/// Public entry point for forcing Nalu-hosted component pages to re-render, intended to be called
/// from a <c>MetadataUpdateHandler</c> in the application assembly to support .NET Hot Reload
/// (Edit-and-Continue) for MauiReactor pages hosted via <see cref="TemplateHost" />.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="TemplateHost" /> — the host Nalu uses for every component-backed page — does not
/// subscribe to MauiReactor's internal hot-reload event, so a <c>MetadataUpdateHandler</c> in the
/// app must call <see cref="InvalidateAllHosts" /> after an EnC delta is applied. See the
/// <c>HotReloadSentinel</c> skill and MauiReactor hot-reload docs for the canonical pattern.
/// </para>
/// <para>
/// Typical wiring in <c>MauiProgram.cs</c>:
/// <code>
/// HotReloadService.HotReloadTriggered += Nalu.HotReload.InvalidateAllHosts;
/// </code>
/// </para>
/// </remarks>
public static class HotReload
{
    private static MethodInfo? _invalidateMethod;

    /// <summary>
    /// Re-renders every live Nalu-hosted component page on the UI thread. Safe to call from a
    /// <c>MetadataUpdateHandler.UpdateApplication</c> (which runs on a non-UI thread).
    /// </summary>
    public static void InvalidateAllHosts()
    {
        var liveHosts = Nalu.Internals.PageNavigationContext.GetLiveHosts();
        if (liveHosts.Count == 0)
        {
            return;
        }

        var app = Application.Current;
        var dispatch =
            app is not null
                ? (Action<Action>)(callback => ((BindableObject)app).Dispatcher.Dispatch(callback))
                : callback => callback();

        dispatch(() =>
        {
            var invalidate = _invalidateMethod ??= FindInvalidateMethod();
            foreach (var host in liveHosts)
            {
                try
                {
                    invalidate.Invoke(host, null);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Nalu.HotReload] Failed to invalidate a host: {ex}");
                }
            }
        });
    }

    private static MethodInfo FindInvalidateMethod()
    {
        // Walk up the hierarchy: TemplateHost -> ... -> VisualNode. The most derived Invalidate()
        // instance method is what MauiReactor's own hosts effectively call. It is protected, so we
        // reflect on the non-public instance method.
        for (var type = typeof(TemplateHost); type is not null; type = type.BaseType)
        {
            var method = type.GetMethod(
                "Invalidate",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public,
                binder: null,
                Type.EmptyTypes,
                modifiers: null);

            if (method is not null)
            {
                return method;
            }
        }

        throw new InvalidOperationException(
            "Could not locate Invalidate() on MauiReactor's VisualNode hierarchy. " +
            "Hot reload of Nalu-hosted pages will not work until this is resolved.");
    }
}