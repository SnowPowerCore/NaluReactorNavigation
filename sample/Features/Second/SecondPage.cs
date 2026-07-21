using MauiReactor;
using Nalu.Interfaces;
using Nalu.Reactor.Navigation.Sample.Features.Third;
using snowcoreBlog.App.Features.Home;
using snowcoreBlog.App.Features.Second;

namespace Nalu.Reactor.Navigation.Sample.Features.Second;

public partial class SecondPage(INavigationService navigation, INavigationServiceProvider navigationServiceProvider) : ComponentWithProps<SecondPageProps>, IEnteringAware<SecondPageProps>, ILeavingGuard, IDisposable
{
    private bool _disposed = false;

    private readonly INavigationService _navigation = navigation;
    private readonly INavigationServiceProvider _navigationServiceProvider = navigationServiceProvider;

    public override VisualNode Render() =>
        ContentPage("Second page", children:
            VStack(
                Button("Go to First Page")
                    .HorizontalOptions(LayoutOptions.Center)
                    .OnClicked(NavigateToFirstPageAsync),

                Button("Go to Third Page")
                    .OnClicked(NavigateToThirdPageAsync)
            )
            .VCenter()
        );

    public ValueTask OnEnteringAsync(SecondPageProps intent)
    {
        Console.WriteLine($"Navigated to {nameof(SecondPage)} with Id: {intent.Id}");
        _ = _navigationServiceProvider.ContextPage;
        return ValueTask.CompletedTask;
    }

    public ValueTask<bool> CanLeaveAsync() =>
        ValueTask.FromResult(true);

    private Task NavigateToFirstPageAsync() =>
        _navigation.GoToAsync(NavigationInfo.Navigation.Relative().Pop().WithIntent(new HomePageProps { PopInfo = "Hello world!" }));

    private Task NavigateToThirdPageAsync() =>
        _navigation.GoToAsync(NavigationInfo.Navigation.Relative().Push<ThirdPage>());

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