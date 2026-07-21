using MauiReactor;
using Nalu.Interfaces;
using Nalu.Reactor.Navigation.Sample.Features.Second;
using snowcoreBlog.App.Features.Home;
using snowcoreBlog.App.Features.Second;

namespace Nalu.Reactor.Navigation.Sample.Features.Home;

public partial class HomePage : Component<HomePageState, HomePageProps>, IAppearingAware<HomePageProps>, IDisposable
{
    private bool _disposed = false;

    [Inject]
    private readonly INavigationService _navigation;

    public override VisualNode Render() =>
        ContentPage(title: "Home", children:
            ScrollView(
                VStack(
                    Image("dotnet_bot.png")
                        .HeightRequest(200)
                        .HCenter()
                        .Set(SemanticProperties.DescriptionProperty, "Cute dot net bot waving hi to you!"),

                    Label("Welcome to Nalu + MauiReactor!")
                        .HCenter(),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync),

                    Button(GetClickedTimes())
                        .OnClicked(NavigateToSecondPageAsync)
                )
                .VCenter()
                .Spacing(25)
                .Padding(30, 0, 30, 60)
            )
        );

    private string GetClickedTimes() =>
        State.Counter == 0
            ? "Click me"
            : string.Format("Clicked {0} times!", State.Counter);

    public ValueTask OnAppearingAsync(HomePageProps intent)
    {
        if (!string.IsNullOrEmpty(intent?.PopInfo))
        {
            Console.WriteLine($"This info has been received from the inner page after popping: {intent.PopInfo}");
        }
        return ValueTask.CompletedTask;
    }

    private Task NavigateToSecondPageAsync() =>
        _navigation.GoToAsync(
            NavigationInfo.Navigation.Relative().Push<SecondPage>().WithIntent(new SecondPageProps { Id = 42 }));

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // TODO: dispose managed state (managed objects)
            }

            // TODO: free unmanaged resources (unmanaged objects) and override finalizer
            // TODO: set large fields to null
            _disposed = true;
        }
    }
}