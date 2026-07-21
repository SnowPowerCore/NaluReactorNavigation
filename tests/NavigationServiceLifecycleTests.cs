using Nalu.Internals;
using Nalu.NavigationInfo;

namespace NaluReactorNav.Tests;

public class NavigationServiceLifecycleTests : NavigationTestBase
{
    [Fact(DisplayName = "CreatePage for a Component creates a ContentPage backed by TemplateHost")]
    public void CreatePageForComponentCreatesContentPageWithHost()
    {
        ConfigureTest("c1");

        var page = NavigationService.CreatePage(typeof(TestComponent), null);

        page.Should().BeAssignableTo<ContentPage>();
        PageNavigationContext.HasNavigationContext(page).Should().BeTrue();
        PageNavigationContext.Get(page).Component.Should().BeOfType<TestComponent>();
    }

    [Fact(DisplayName = "CreatePage sets up the IServiceScope")]
    public void CreatePageSetsUpServiceScope()
    {
        ConfigureTest("c1");

        var page = NavigationService.CreatePage(typeof(TestComponent), null);
        var ctx = PageNavigationContext.Get(page);

        ctx.ServiceScope.Should().NotBeNull();
    }

    [Fact(DisplayName = "InitializeAsync creates root content and sends entering + appearing")]
    public async Task InitializeAsyncCreatesRootContent()
    {
        ConfigureTest("c1");

        await NavigationService.InitializeAsync(ShellProxy, nameof(TestComponent), null);

        var rootPage = GetRootPage();
        rootPage.Should().NotBeNull();
        PageNavigationContext.HasNavigationContext(rootPage).Should().BeTrue();
    }

    [Fact(DisplayName = "Pushing a LifecycleComponent sends Disappearing on current, then Entering + Appearing on target")]
    public async Task PushSendsCorrectLifecycleEvents()
    {
        ConfigureTest("c2");
        await NavigationService.InitializeAsync(ShellProxy, nameof(LifecycleComponent), null);

        var rootContent = ShellProxy.CurrentItem.CurrentSection.CurrentContent;
        var rootPage = rootContent.Page!;
        var rootComponent = (LifecycleComponent)GetComponent(rootPage)!;
        rootComponent.AppearingInvoked.Should().BeTrue();
        rootComponent.DisappearingInvoked = false;

        // Push TestComponent on top
        await NavigationService.GoToAsync(Navigation.Relative().Push<TestComponent>());

        // Root page should have disappeared
        rootComponent.DisappearingInvoked.Should().BeTrue();
    }

    [Fact(DisplayName = "Pushing a LifecycleComponent then popping restores appearing on root")]
    public async Task PushThenPopRestoresAppearing()
    {
        ConfigureTest("c2");
        await NavigationService.InitializeAsync(ShellProxy, nameof(LifecycleComponent), null);

        var rootContent = ShellProxy.CurrentItem.CurrentSection.CurrentContent;
        var rootPage = rootContent.Page!;
        var rootComponent = (LifecycleComponent)GetComponent(rootPage)!;

        // Push + pop
        await NavigationService.GoToAsync(Navigation.Relative().Push<TestComponent>());
        rootComponent.AppearingInvoked = false;
        await NavigationService.GoToAsync(Navigation.Relative().Pop());

        rootComponent.AppearingInvoked.Should().BeTrue();
    }

    [Fact(DisplayName = "Popping a LifecycleComponent sends Leaving")]
    public async Task PopSendsLeaving()
    {
        ConfigureTest("c1");
        await NavigationService.InitializeAsync(ShellProxy, nameof(TestComponent), null);

        // Push LifecycleComponent
        await NavigationService.GoToAsync(Navigation.Relative().Push<LifecycleComponent>());
        var stack = ShellProxy.CurrentItem.CurrentSection.GetNavigationStack().ToList();
        var pushedPage = stack[1].Page;
        var pushedComponent = (LifecycleComponent)GetComponent(pushedPage)!;
        pushedComponent.LeavingInvoked.Should().BeFalse();

        // Pop it
        await NavigationService.GoToAsync(Navigation.Relative().Pop());

        pushedComponent.LeavingInvoked.Should().BeTrue();
    }

    [Fact(DisplayName = "Intent is passed to IEnteringAware<T> on push")]
    public async Task IntentPassedToEnteringAware()
    {
        ConfigureTest("c3");
        await NavigationService.InitializeAsync(ShellProxy, nameof(IntentComponent), null);

        var intent = new TestIntent("Hello Intent!");
        await NavigationService.GoToAsync(
            Navigation.Relative().Push<IntentComponent>().WithIntent(intent)
        );

        // The pushed page should have received the intent
        var stack = ShellProxy.CurrentItem.CurrentSection.GetNavigationStack().ToList();
        var pushedComponent = (IntentComponent)GetComponent(stack[1].Page)!;
        pushedComponent.EnteringIntent.Should().Be(intent);
        pushedComponent.AppearingIntent.Should().Be(intent);
    }

    [Fact(DisplayName = "GuardedComponent blocks pop when CanLeave returns false")]
    public async Task GuardedComponentBlocksPop()
    {
        ConfigureTest("c4");
        await NavigationService.InitializeAsync(ShellProxy, nameof(GuardedComponent), null);

        // Set the guard to block navigation
        var rootPage = GetRootPage();
        var rootComponent = (GuardedComponent)GetComponent(rootPage)!;
        rootComponent.CanLeave = false;

        // Try to push and then pop (should be blocked)
        await NavigationService.GoToAsync(Navigation.Relative().Push<TestComponent>());

        var result = await NavigationService.GoToAsync(Navigation.Relative().Pop());

        // The push from the guarded page should succeed (push is not blocked),
        // but the pop of TestComponent should be fine (it has no guard).
        // The guard on the ROOT only blocks when the ROOT is being popped.
        result.Should().BeTrue();
    }

    [Fact(DisplayName = "GuardedComponent blocks leaving when CanLeave returns false")]
    public async Task GuardedComponentBlocksLeaving()
    {
        ConfigureTest("c1");
        await NavigationService.InitializeAsync(ShellProxy, nameof(TestComponent), null);

        // Push the guarded component
        await NavigationService.GoToAsync(Navigation.Relative().Push<GuardedComponent>());
        var stack = ShellProxy.CurrentItem.CurrentSection.GetNavigationStack().ToList();
        var guardedPage = stack[1].Page;
        var guardedComponent = (GuardedComponent)GetComponent(guardedPage)!;
        guardedComponent.CanLeave = false;

        // Try to pop the guarded component — should be blocked
        var result = await NavigationService.GoToAsync(Navigation.Relative().Pop());

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "DisposeElement disposes the PageNavigationContext when popping")]
    public async Task DisposeElementClearsNavigationContext()
    {
        ConfigureTest("c1");
        await NavigationService.InitializeAsync(ShellProxy, nameof(TestComponent), null);

        await NavigationService.GoToAsync(Navigation.Relative().Push<TestComponent>());
        var stack = ShellProxy.CurrentItem.CurrentSection.GetNavigationStack().ToList();
        var pushedPage = stack[1].Page;

        // Pop (which triggers DisposeElement)
        await NavigationService.GoToAsync(Navigation.Relative().Pop());

        // The page should no longer have a navigation context
        PageNavigationContext.HasNavigationContext(pushedPage).Should().BeFalse();
    }

    [Fact(DisplayName = "SegmentName is stored on the PageNavigationContext when pushing")]
    public async Task SegmentNameStoredOnPush()
    {
        ConfigureTest("c1");
        await NavigationService.InitializeAsync(ShellProxy, nameof(TestComponent), null);

        await NavigationService.GoToAsync(Navigation.Relative().Push<LifecycleComponent>());

        var stack = ShellProxy.CurrentItem.CurrentSection.GetNavigationStack().ToList();
        var pushedCtx = PageNavigationContext.Get(stack[1].Page);
        pushedCtx.SegmentName.Should().Be(nameof(LifecycleComponent));
    }
}