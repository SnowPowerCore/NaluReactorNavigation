using MauiReactor;
using Nalu.Interfaces;

namespace NaluReactorNav.Tests;

#pragma warning disable SA1402 // File may only contain a single type
#pragma warning disable CA1859 // Use concrete types when possible for performance

// ── Test Components ───────────────────────────────────────────────────

/// <summary>
/// A minimal test component that renders a ContentPage.
/// </summary>
public partial class TestComponent : Component
{
    public override VisualNode Render() => ContentPage("Test");
}

/// <summary>
/// A test component that implements all lifecycle interfaces.
/// </summary>
public partial class LifecycleComponent : Component, IEnteringAware, IAppearingAware, IDisappearingAware, ILeavingAware
{
    public bool EnteringInvoked { get; set; }
    public bool AppearingInvoked { get; set; }
    public bool DisappearingInvoked { get; set; }
    public bool LeavingInvoked { get; set; }

    public override VisualNode Render() => ContentPage("Lifecycle");

    public ValueTask OnEnteringAsync()
    {
        EnteringInvoked = true;
        return ValueTask.CompletedTask;
    }

    public ValueTask OnAppearingAsync()
    {
        AppearingInvoked = true;
        return ValueTask.CompletedTask;
    }

    public ValueTask OnDisappearingAsync()
    {
        DisappearingInvoked = true;
        return ValueTask.CompletedTask;
    }

    public ValueTask OnLeavingAsync()
    {
        LeavingInvoked = true;
        return ValueTask.CompletedTask;
    }
}

/// <summary>
/// A test component that implements intent-aware lifecycle interfaces.
/// </summary>
public partial class IntentComponent : Component, IEnteringAware<TestIntent>, IAppearingAware<TestIntent>
{
    public TestIntent? EnteringIntent { get; private set; }
    public TestIntent? AppearingIntent { get; private set; }

    public override VisualNode Render() => ContentPage("Intent");

    public ValueTask OnEnteringAsync(TestIntent intent)
    {
        EnteringIntent = intent;
        return ValueTask.CompletedTask;
    }

    public ValueTask OnAppearingAsync(TestIntent intent)
    {
        AppearingIntent = intent;
        return ValueTask.CompletedTask;
    }
}

/// <summary>
/// A test component that implements a leaving guard.
/// </summary>
public partial class GuardedComponent : Component, ILeavingGuard
{
    public bool CanLeave { get; set; } = true;

    public override VisualNode Render() => ContentPage("Guarded");

    public ValueTask<bool> CanLeaveAsync() => ValueTask.FromResult(CanLeave);
}

/// <summary>
/// A test component that implements IDisposable.
/// </summary>
public partial class DisposableComponent : Component, IDisposable
{
    public bool Disposed { get; private set; }

    public override VisualNode Render() => ContentPage("Disposable");

    public void Dispose() => Disposed = true;
}

// ── Test Intents ──────────────────────────────────────────────────────

public record TestIntent(string Message);

public record SecondIntent(int Value);