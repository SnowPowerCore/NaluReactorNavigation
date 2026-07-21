using MauiReactor;
using Nalu.Reactor.Navigation.Sample.Features.Home;
using Nalu.Reactor.Navigation.Sample.Features.Settings;
using Nalu.Reactor.Navigation.Sample.Features.TabThree;
using Nalu.Reactor.Navigation.Sample.Features.TabTwo;

namespace Nalu.Reactor.Navigation.Sample;

/// <summary>
/// The root application component.
/// Uses <see cref="NavigationHost" /> to wrap a MauiReactor Shell visual node,
/// with ShellContent items backed by MauiReactor components.
/// </summary>
public partial class App : Component
{
    public override VisualNode Render() =>
        new NavigationHost(() =>
            Shell(
                FlyoutItem("Home",
                    ShellContent("Home")
                        .Set(NavigationInfo.Navigation.PageTypeProperty, typeof(HomePage))
                ),
                FlyoutItem("Second Tab",
                    ShellContent("SecondTab")
                        .Set(NavigationInfo.Navigation.PageTypeProperty, typeof(TabTwoPage))
                ),
                FlyoutItem("Three Tab",
                    ShellContent("ThirdTab")
                        .Set(NavigationInfo.Navigation.PageTypeProperty, typeof(TabThreePage))
                ),
                FlyoutItem("Settings",
                    ShellContent("Settings")
                        .Set(NavigationInfo.Navigation.PageTypeProperty, typeof(SettingsPage))
                )
            )
        );
}