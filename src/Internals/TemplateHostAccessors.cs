using System.Runtime.CompilerServices;
using MauiReactor;

namespace Nalu.Internals;

/// <summary>
/// Provides unsafe access to <see cref="TemplateHost"/> internals to help the GC reclaim
/// the component tree immediately after <see cref="TemplateHost.Stop"/> is called.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="TemplateHost._root"/> is a <c>private readonly</c> field that holds a strong
/// reference to the root <see cref="VisualNode"/> (the Component). After <c>Stop()</c>,
/// the component tree is unmounted but the reference is never cleared. This means the
/// (potentially large) component tree stays alive until the <see cref="TemplateHost"/>
/// itself is garbage-collected, which may be delayed across GC generations.
/// </para>
/// <para>
/// By nulling <c>_root</c> during disposal, the component tree becomes independently
/// unreachable and can be collected in Gen 0/1 rather than waiting for the host to
/// reach Gen 2.
/// </para>
/// </remarks>
internal static class TemplateHostAccessors
{
    /// <summary>
    /// Provides unsafe read/write access to <see cref="TemplateHost"/>'s private
    /// <c>_root</c> field (the root <see cref="VisualNode"/>, typically a <see cref="Component"/>).
    /// </summary>
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_root")]
    internal extern static ref VisualNode? GetRoot(TemplateHost host);
}
