using MauiReactor;
using Nalu.Extensions;
using Nalu.Interfaces;
using Nalu.Reactor.Navigation.Sample.Features.Home;
using Nalu.Reactor.Navigation.Sample.Features.Second;
using Nalu.Reactor.Navigation.Sample.Features.Settings;
using Nalu.Reactor.Navigation.Sample.Features.TabThree;
using Nalu.Reactor.Navigation.Sample.Features.TabTwo;
using Nalu.Reactor.Navigation.Sample.Features.Third;

namespace Nalu.Reactor.Navigation.Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiReactorApp<App>()
            .UseNaluNavigation(config => config
                .AddComponent<HomePage>()
                .AddComponent<SecondPage>()
                .AddComponent<ThirdPage>()
                .AddComponent<TabTwoPage>()
                .AddComponent<TabThreePage>()
                .AddComponent<SettingsPage>()
                .WithLeakDetectorState(NavigationLeakDetectorState.EnabledWithDebugger)
            );

        return builder.Build();
    }
}