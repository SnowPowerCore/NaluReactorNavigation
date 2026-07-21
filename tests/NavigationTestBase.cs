using System.Text;
using MauiReactor;
using Nalu;
using Nalu.Interfaces;
using Nalu.Internals;
using Nalu.NavigationInfo;
using Nalu.ShellInfo;
using Page = Microsoft.Maui.Controls.Page;

namespace NaluReactorNav.Tests;

/// <summary>
/// Base class for navigation engine tests that need a mocked Shell and NavigationService.
/// </summary>
public abstract class NavigationTestBase
{
    internal static readonly AsyncLocal<IServiceProvider> ServiceLocator = new();

    internal IServiceProvider ServiceProvider { get; private set; } = null!;
    internal NavigationService NavigationService { get; private set; } = null!;
    internal INavigationConfiguration Configuration { get; private set; } = null!;
    internal IShellProxy ShellProxy { get; private set; } = null!;

    // ── In-memory Shell hierarchy proxies ──────────────────────────────

    internal class TestShellItemProxy(string segmentName) : IShellItemProxy
    {
        private IShellSectionProxy? _currentSection;

        public string SegmentName { get; } = segmentName;
        public IShellSectionProxy CurrentSection
        {
            get => _currentSection ?? Sections[0];
            set => _currentSection = value;
        }
        public IReadOnlyList<IShellSectionProxy> Sections { get; } = new List<IShellSectionProxy>();
        public IShellProxy Parent { get; set; } = null!;
    }

    internal class TestShellSectionProxy(string segmentName) : IShellSectionProxy
    {
        private readonly List<List<Page>> _navigationStacks = [];
        private IShellContentProxy? _currentContent;

        public string SegmentName { get; } = segmentName;
        public IShellContentProxy CurrentContent
        {
            get => _currentContent ?? Contents[0];
            set => _currentContent = value;
        }
        public IReadOnlyList<IShellContentProxy> Contents { get; } = new List<IShellContentProxy>();
        public IShellItemProxy Parent { get; set; } = null!;
        public void Dispose() { }

        private int CurrentContentIndex
        {
            get
            {
                for (var i = 0; i < Contents.Count; i++)
                {
                    if (Contents[i] == CurrentContent) return i;
                }
                return -1;
            }
        }

        public IEnumerable<NavigationStackPage> GetNavigationStack(IShellContentProxy? content = null)
        {
            EnsureStacks();
            content ??= CurrentContent;
            if (content.Page is null) yield break;

            var baseRoute = $"//{Parent.SegmentName}/{SegmentName}/{content.SegmentName}";
            yield return new NavigationStackPage(baseRoute, content.SegmentName, content.Page, false);

            if (content.Parent.CurrentContent != content) yield break;

            var navigationStack = _navigationStacks[CurrentContentIndex];
            var route = new StringBuilder(baseRoute);

            foreach (var stackPage in navigationStack)
            {
                var ctx = PageNavigationContext.HasNavigationContext(stackPage) ? PageNavigationContext.Get(stackPage) : null;
                var segmentName = ctx?.SegmentName ?? NavigationSegmentAttribute.GetSegmentName(stackPage.GetType());
                route.Append('/');
                route.Append(segmentName);
                yield return new NavigationStackPage(route.ToString(), segmentName, stackPage, false);
            }
        }

        public void RemoveStackPages(int count = -1)
        {
            EnsureStacks();
            var navigationStack = _navigationStacks[CurrentContentIndex];
            if (count < 0) count = navigationStack.Count;
            while (count-- > 0 && navigationStack.Count > 0)
            {
                navigationStack.RemoveAt(navigationStack.Count - 1);
            }
        }

        internal void Push(Page page) { EnsureStacks(); _navigationStacks[CurrentContentIndex].Add(page); }
        internal void Pop() { EnsureStacks(); _navigationStacks[CurrentContentIndex].RemoveAt(_navigationStacks[CurrentContentIndex].Count - 1); }
        private void EnsureStacks() { while (_navigationStacks.Count < Contents.Count) _navigationStacks.Add([]); }
    }

    internal class TestShellContentProxy(Type componentType, string segmentName) : IShellContentProxy
    {
        public string SegmentName { get; } = segmentName;
        public bool HasGuard => Page is { } page && NavigationHelper.GetLifecycleTarget(page) is ILeavingGuard;
        public IShellSectionProxy Parent { get; set; } = null!;
        public Page? Page { get; private set; }

        public Page GetOrCreateContent()
        {
            if (Page is not null) return Page;
            var navService = (NavigationService)ServiceLocator.Value!.GetRequiredService<INavigationService>();
            Page = navService.CreatePage(componentType, null);
            PageNavigationContext.Get(Page).SegmentName = SegmentName;
            return Page;
        }

        public void DestroyContent()
        {
            if (Page is { } page)
            {
                PageNavigationContext.Dispose(page);
                Page = null;
            }
        }
    }

    // ── Shell hierarchy parser ─────────────────────────────────────────

    /// <summary>
    /// Sets up the test DI container, NavigationService, and mocked IShellProxy.
    /// <paramref name="shellContents" /> uses compact notation:
    /// "c1,c2" = two ShellContents with TestComponent and LifecycleComponent.
    /// Each digit maps to a test component type.
    /// </summary>
    internal void ConfigureTest(string shellContents, Action<NavigationConfigurator>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddScoped<INavigationServiceProviderInternal, NavigationServiceProvider>();
        services.AddScoped<INavigationServiceProvider>(sp => sp.GetRequiredService<INavigationServiceProviderInternal>());

        var configurator = new NavigationConfigurator(services, typeof(NavigationTestBase));
        configurator.AddComponent<TestComponent>();
        configurator.AddComponent<LifecycleComponent>();
        configurator.AddComponent<IntentComponent>();
        configurator.AddComponent<GuardedComponent>();
        configurator.AddComponent<DisposableComponent>();
        configure?.Invoke(configurator);

        services.AddSingleton<INavigationService, NavigationService>();
        ServiceProvider = services.BuildServiceProvider();
        ServiceLocator.Value = ServiceProvider;

        NavigationService = (NavigationService)ServiceProvider.GetRequiredService<INavigationService>();
        Configuration = ServiceProvider.GetRequiredService<INavigationConfiguration>();

        ShellProxy = Substitute.For<IShellProxy>();
        var items = GenerateShellProxies(shellContents);
        var contentMap = items.SelectMany(i => i.Sections).SelectMany(s => s.Contents).ToDictionary(c => c.SegmentName);

        ShellProxy.Items.Returns(items);
        ShellProxy.CurrentItem.Returns(items[0]);
        ShellProxy.ProposeNavigation(Arg.Any<INavigationInfo>()).Returns(true);
        ShellProxy.CommitNavigationAsync(Arg.Any<Action?>()).Returns(callInfo => { callInfo.Arg<Action?>()?.Invoke(); return Task.CompletedTask; });
        ShellProxy.GetContent(Arg.Any<string>()).Returns(callInfo =>
        {
            var key = callInfo.Arg<string>();
            if (contentMap.TryGetValue(key, out var content)) return content;
            throw new KeyNotFoundException($"Content segment '{key}' not found. Available: {string.Join(", ", contentMap.Keys)}");
        });

        ShellProxy.When(s => s.InitializeWithContent(Arg.Any<string>())).Do(callInfo =>
        {
            var key = callInfo.Arg<string>();
            if (!contentMap.TryGetValue(key, out var content)) return;
            ((TestShellSectionProxy)content.Parent).CurrentContent = content;
            ((TestShellItemProxy)content.Parent.Parent).CurrentSection = content.Parent;
            ShellProxy.CurrentItem.Returns(content.Parent.Parent);
        });

        ShellProxy.SelectContentAsync(Arg.Any<string>()).Returns(callInfo =>
        {
            var key = callInfo.Arg<string>();
            if (!contentMap.TryGetValue(key, out var content)) return Task.CompletedTask;
            ((TestShellSectionProxy)content.Parent).CurrentContent = content;
            ((TestShellItemProxy)content.Parent.Parent).CurrentSection = content.Parent;
            ShellProxy.CurrentItem.Returns(content.Parent.Parent);
            return Task.CompletedTask;
        });

        ShellProxy.PushAsync(Arg.Any<string>(), Arg.Any<Page>()).Returns(callInfo =>
        {
            var page = callInfo.Arg<Page>();
            ((TestShellSectionProxy)ShellProxy.CurrentItem.CurrentSection).Push(page);
            return Task.CompletedTask;
        });

        ShellProxy.PopAsync(Arg.Any<IShellSectionProxy?>()).Returns(callInfo =>
        {
            var section = (TestShellSectionProxy)(callInfo.Arg<IShellSectionProxy?>() ?? ShellProxy.CurrentItem.CurrentSection);
            section.Pop();
            return Task.CompletedTask;
        });

        // Wire up the Location/State that the engine reads
        ShellProxy.Location.Returns("//i1/s1/c1");
        ShellProxy.State.Returns("//c1");
    }

    private List<IShellItemProxy> GenerateShellProxies(string shellContents)
    {
        var pageTypeMap = new Dictionary<char, Type>
        {
            { '1', typeof(TestComponent) },
            { '2', typeof(LifecycleComponent) },
            { '3', typeof(IntentComponent) },
            { '4', typeof(GuardedComponent) },
            { '5', typeof(DisposableComponent) },
        };

        var items = new List<IShellItemProxy>();
        var sections = shellContents.Split(',', StringSplitOptions.RemoveEmptyEntries);

        var item = new TestShellItemProxy("i1") { Parent = ShellProxy };
        var section = new TestShellSectionProxy("s1") { Parent = item };
        ((IList<IShellSectionProxy>)item.Sections).Add(section);
        items.Add(item);

        foreach (var s in sections)
        {
            var trimmed = s.Trim();
            if (trimmed.Length < 2 || trimmed[0] != 'c') continue;
            var digit = trimmed[1];
            if (!pageTypeMap.TryGetValue(digit, out var type)) continue;
            var segmentName = type.Name;
            ((IList<IShellContentProxy>)section.Contents).Add(new TestShellContentProxy(type, segmentName) { Parent = section });
        }

        return items;
    }

    internal Page GetRootPage()
    {
        var content = ShellProxy.CurrentItem.CurrentSection.CurrentContent;
        return content.GetOrCreateContent();
    }

    internal Component? GetComponent(Page page)
    {
        return PageNavigationContext.Get(page).Component;
    }
}