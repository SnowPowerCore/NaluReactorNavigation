namespace NaluReactorNav.Tests;

/// <summary>
/// A stub IDispatcher implementation for unit tests that don't have a UI thread.
/// </summary>
internal sealed class TestDispatcher : IDispatcher
{
    public bool IsDispatchRequired => false;

    public static IDispatcherTimer GetTimer(TimeSpan interval) =>
        new TestDispatcherTimer { Interval = interval };

    public IDispatcherTimer CreateTimer()
    {
        return new TestDispatcherTimer();
    }

    public bool Dispatch(Action action)
    {
        action();
        return true;
    }

    public bool DispatchDelayed(TimeSpan delay, Action action)
    {
        action();
        return true;
    }
}

internal sealed class TestDispatcherProvider : IDispatcherProvider
{
    private readonly TestDispatcher _dispatcher = new();

    public IDispatcher GetForCurrentThread() => _dispatcher;
}

internal sealed class TestDispatcherTimer : IDispatcherTimer
{
    public TimeSpan Interval { get; set; }
    public bool IsRunning { get; private set; }
    public bool IsRepeating { get; set; }
    public void Start() => IsRunning = true;
    public void Stop() => IsRunning = false;

    public event EventHandler? Tick;
}