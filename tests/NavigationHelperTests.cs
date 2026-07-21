using Nalu;
using Nalu.NavigationInfo;

namespace NaluReactorNav.Tests;

public class NavigationHelperTests : NavigationTestBase
{
    [Fact(DisplayName = "GetLifecycleTarget returns the Component for component-backed pages")]
    public void GetLifecycleTargetReturnsComponentForComponentPages()
    {
        ConfigureTest("c1");

        var page = GetRootPage();
        var target = NavigationHelper.GetLifecycleTarget(page);

        target.Should().BeOfType<TestComponent>();
    }

    [Fact(DisplayName = "GetLifecycleTarget returns the Component implementing IAppearingAware")]
    public void GetLifecycleTargetReturnsLifecycleComponent()
    {
        ConfigureTest("c2");

        var page = GetRootPage();
        var target = NavigationHelper.GetLifecycleTarget(page);

        target.Should().BeOfType<LifecycleComponent>();
    }

    [Fact(DisplayName = "GetPageType returns the Component type directly for Component subclasses")]
    public void GetPageTypeReturnsComponentTypeForComponents()
    {
        ConfigureTest("c1");

        var result = NavigationHelper.GetPageType(typeof(TestComponent), Configuration);

        result.Should().Be<TestComponent>();
    }

    [Fact(DisplayName = "GetPageType throws for unknown types that are not Page or Component")]
    public void GetPageTypeThrowsForUnknownTypes()
    {
        ConfigureTest("c1");

        var act = () => NavigationHelper.GetPageType(typeof(string), Configuration);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact(DisplayName = "GetSegmentName derives from ComponentType when no explicit SegmentName")]
    public void GetSegmentNameDerivesFromComponentType()
    {
        ConfigureTest("c1");

        var segment = new NavigationSegment { Type = typeof(TestComponent) };
        var name = NavigationHelper.GetSegmentName(segment, Configuration);

        name.Should().Be(nameof(TestComponent));
    }
}