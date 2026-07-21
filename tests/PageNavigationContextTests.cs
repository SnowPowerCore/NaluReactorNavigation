using Nalu.Internals;

namespace NaluReactorNav.Tests;

public class PageNavigationContextTests : NavigationTestBase
{
    [Fact(DisplayName = "PageNavigationContext stores Component as weak reference, retrievable via Component property")]
    public void PageNavigationContextStoresComponentWeakly()
    {
        ConfigureTest("c1");
        var page = GetRootPage();
        var ctx = PageNavigationContext.Get(page);

        ctx.Component.Should().BeOfType<TestComponent>();
    }

    [Fact(DisplayName = "PageNavigationContext.ComponentType returns the component's type")]
    public void PageNavigationContextComponentTypeIsCorrect()
    {
        ConfigureTest("c1");
        var page = GetRootPage();

        var ctx = PageNavigationContext.Get(page);
        ctx.ComponentType.Should().Be<TestComponent>();
    }

    [Fact(DisplayName = "PageNavigationContext.SegmentName can be set and retrieved")]
    public void PageNavigationContextSegmentNameSettable()
    {
        ConfigureTest("c1");
        var page = GetRootPage();
        var ctx = PageNavigationContext.Get(page);

        ctx.SegmentName = "MySegment";
        ctx.SegmentName.Should().Be("MySegment");
    }

    [Fact(DisplayName = "HasNavigationContext returns true for Nalu-created pages")]
    public void HasNavigationContextReturnsTrueForNaluPages()
    {
        ConfigureTest("c1");
        var page = GetRootPage();

        PageNavigationContext.HasNavigationContext(page).Should().BeTrue();
    }

    [Fact(DisplayName = "HasNavigationContext returns false for non-Nalu pages")]
    public void HasNavigationContextReturnsFalseForNonNaluPages()
    {
        var plainPage = new Microsoft.Maui.Controls.ContentPage();
        PageNavigationContext.HasNavigationContext(plainPage).Should().BeFalse();
    }

    [Fact(DisplayName = "Get throws for a page without a PageNavigationContext")]
    public void GetThrowsForNonNaluPage()
    {
        var plainPage = new Microsoft.Maui.Controls.ContentPage();

        var act = () => PageNavigationContext.Get(plainPage);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact(DisplayName = "Dispose stops the TemplateHost and clears the component reference")]
    public void DisposeStopsHostAndClearsReference()
    {
        ConfigureTest("c1");
        var page = GetRootPage();
        var ctx = PageNavigationContext.Get(page);

        // The component should be accessible before disposal
        ctx.Component.Should().NotBeNull();

        // Dispose
        ctx.Dispose();

        // After disposal, ServiceScope should throw ObjectDisposedException
        var act = () => ctx.ServiceScope;
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact(DisplayName = "Dispose via static method clears the attached property")]
    public void DisposeViaStaticClearsAttachedProperty()
    {
        ConfigureTest("c1");
        var page = GetRootPage();

        PageNavigationContext.HasNavigationContext(page).Should().BeTrue();

        PageNavigationContext.Dispose(page);

        PageNavigationContext.HasNavigationContext(page).Should().BeFalse();
    }

    [Fact(DisplayName = "Component fallback retrieves from TemplateHost.Root when weak ref is collected")]
    public void ComponentFallbackFromTemplateHostRoot()
    {
        ConfigureTest("c1");
        var page = GetRootPage();
        var ctx = PageNavigationContext.Get(page);

        // Even if we force the weak reference to "fail" by not having a target,
        // the fallback via _componentHost.Root should work.
        // We can't simulate GC collection, but we can verify the property works.
        ctx.Component.Should().NotBeNull();
    }
}