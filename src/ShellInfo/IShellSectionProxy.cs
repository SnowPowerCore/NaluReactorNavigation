using Nalu.Internals;

namespace Nalu.ShellInfo;

internal interface IShellSectionProxy
{
    string SegmentName { get; }
    IShellContentProxy CurrentContent { get; }
    IReadOnlyList<IShellContentProxy> Contents { get; }
    IShellItemProxy Parent { get; }
    IEnumerable<NavigationStackPage> GetNavigationStack(IShellContentProxy? content = null);
    void RemoveStackPages(int count = -1);
}