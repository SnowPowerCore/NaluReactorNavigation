using Nalu.NavigationInfo;

namespace NaluReactorNav.Tests;

public class NavigationBuilderTests
{
    [Fact(DisplayName = "Relative().Push<TComponent> creates a segment with the component type")]
    public void RelativePushComponentCreatesSegment()
    {
        var nav = Navigation.Relative().Push<TestComponent>();

        nav.Should().HaveCount(1);
        nav[0].Type.Should().Be<TestComponent>();
    }

    [Fact(DisplayName = "Relative().Push<TComponent>.WithIntent stores the intent")]
    public void RelativePushComponentWithIntentStoresIntent()
    {
        var intent = new TestIntent("test");

        var nav = Navigation.Relative().Push<IntentComponent>().WithIntent(intent);

        nav.Intent.Should().Be(intent);
    }

    [Fact(DisplayName = "Absolute().Root<TComponent> creates an absolute navigation")]
    public void AbsoluteRootComponentCreatesAbsoluteNavigation()
    {
        var nav = Navigation.Absolute().Root<TestComponent>();

        nav.IsAbsolute.Should().BeTrue();
        nav.Should().HaveCount(1);
        nav[0].Type.Should().Be<TestComponent>();
    }

    [Fact(DisplayName = "Absolute().Root<TComponent>.Add<TComponent2> adds a second segment")]
    public void AbsoluteRootAddCreatesMultipleSegments()
    {
        var nav = Navigation.Absolute()
                            .Root<TestComponent>()
                            .Add<LifecycleComponent>();

        nav.Should().HaveCount(2);
        nav[0].Type.Should().Be<TestComponent>();
        nav[1].Type.Should().Be<LifecycleComponent>();
    }

    [Fact(DisplayName = "Multiple pops create correct segments")]
    public void MultiplePopsCreateCorrectSegments()
    {
        var nav = Navigation.Relative()
                            .Pop()
                            .Pop();

        nav.Should().HaveCount(2);
        nav[0].SegmentName.Should().Be(NavigationPop.PopRoute);
        nav[1].SegmentName.Should().Be(NavigationPop.PopRoute);
    }

    [Fact(DisplayName = "Navigation.Path reflects the structure")]
    public void NavigationPathReflectsStructure()
    {
        var nav = Navigation.Absolute().Root<TestComponent>().Add<LifecycleComponent>();

        nav.Path.Should().Be($"//{nameof(TestComponent)}/{nameof(LifecycleComponent)}");
    }

    [Fact(DisplayName = "Relative navigation Path does not start with //")]
    public void RelativeNavigationPathNoLeadingSlashes()
    {
        var nav = Navigation.Relative().Push<TestComponent>();

        nav.Path.Should().Be(nameof(TestComponent));
        nav.Path.Should().NotStartWith("//");
    }
}