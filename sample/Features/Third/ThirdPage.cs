using MauiReactor;
using Nalu.Interfaces;
using Nalu.Reactor.Navigation.Sample.Features.Home;
using snowcoreBlog.App.Features.Home;

namespace Nalu.Reactor.Navigation.Sample.Features.Third;

public partial class ThirdPage(INavigationService navigation) : Component, IAppearingAware, ILeavingGuard, IDisposable
{
    private bool _disposed = false;

    private readonly INavigationService _navigation = navigation;

    public override VisualNode Render() =>
        ContentPage("Second page", children:
            VStack(
                VStack(
                    Button("Go to First Page")
                        .HorizontalOptions(LayoutOptions.Center)
                        .OnClicked(NavigateToFirstPageAsync)
                )
                .VCenter()
            )
        );

    public ValueTask OnAppearingAsync()
    {
        return ValueTask.CompletedTask;
    }

    public ValueTask<bool> CanLeaveAsync() =>
        ValueTask.FromResult(true);

    private Task NavigateToFirstPageAsync() =>
        _navigation.GoToAsync(NavigationInfo.Navigation.Absolute().Root<HomePage>().WithIntent(new HomePageProps { PopInfo = "Hello world!" }));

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