namespace NaluReactorNav.Tests;

/// <summary>
/// Sets up the MAUI dispatcher stub for all tests in the assembly.
/// Registered as an xUnit v3 assembly fixture.
/// </summary>
public sealed class DispatcherSetup : IDisposable
{
    private readonly IDispatcherProvider? _previous;

    public DispatcherSetup()
    {
        _previous = DispatcherProvider.Current;
        DispatcherProvider.SetCurrent(new TestDispatcherProvider());
    }

    public void Dispose()
    {
        if (_previous is not null)
        {
            DispatcherProvider.SetCurrent(_previous);
        }
    }
}