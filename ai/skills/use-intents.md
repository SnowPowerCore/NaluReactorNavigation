# Skill: Navigation intents & AwaitableIntent

> **When to use:** the task involves passing data to a page ("send an id to the detail page"),
> returning a value from a pushed page ("pick a contact and return it"), or using
> `AwaitableIntent<T>`.

## What an "intent" is

An intent is an **arbitrary object** attached to a navigation request via `.WithIntent(...)`.
The engine delivers it to the target page's generic lifecycle hook:

```csharp
public class SecondPageProps { public int Id { get; set; } }

await _navigation.GoToAsync(
    Navigation.Relative().Push<SecondPage>().WithIntent(new SecondPageProps { Id = 42 }));

// inside SecondPage
public ValueTask OnAppearingAsync(SecondPageProps intent)
{
    State.Id = intent?.Id ?? 0;
    return ValueTask.CompletedTask;
}
```

Rules:
- One intent per navigation request (set via `WithIntent`; the property is `INavigationInfo.Intent`).
- The intent type must match the generic argument of the target's `IAppearingAware<TIntent>` /
  `IEnteringAware<TIntent>`. Mismatch → `InvalidOperationException`.
- Whether the non-generic hook also fires is controlled by `NavigationIntentBehavior`
  (see `implement-lifecycle.md`).

## Returning a result: `AwaitableIntent<T>`

When the pushed page must **return** a value to the caller (think: picker dialogs, editors,
confirm flows), derive the intent from `AwaitableIntent<T>` (or the non-generic `AwaitableIntent`)
in `Nalu.Interfaces`.

### 1. Define the awaitable intent

```csharp
using Nalu.Interfaces;

public class ContactPickerIntent : AwaitableIntent<Contact>
{
    public string? PreselectedId { get; set; }
}
```

`AwaitableIntent<T>` is **awaitable** — `await intent` yields the `T` once `SetResult` is called.

### 2. Caller pushes the page and awaits the intent

Use the convenience extension `ResolveIntentAsync<TPage, TResult>` in `Nalu.Extensions`:

```csharp
using Nalu.Extensions;

var intent = new ContactPickerIntent { PreselectedId = currentId };
Contact chosen = await _navigation.ResolveIntentAsync<ContactPickerPage, Contact>(intent);
// chosen == default(Contact) if the picker never called SetResult (e.g. user backed out)
```

`ResolveIntentAsync<TPage, TResult>`:
- pushes `<TPage>` via `Navigation.Relative().Push<TPage>().WithIntent(intent)`,
- awaits the intent,
- returns the result (or `default!` if none was set),
- rethrows if the page called `intent.SetException(ex)`.

There is also a non-generic `ResolveIntentAsync<TPage>(intent)` when the page only signals
completion with no payload.

### 3. Picker page resolves the intent

The pushed page receives the intent through the normal hook and, at some point, fulfills it:

```csharp
public partial class ContactPickerPage : Component<ContactPickerState, ContactPickerIntent>, ILeavingAware
{
    [Inject] private readonly INavigationService _navigation;

    public ValueTask OnAppearingAsync(ContactPickerIntent intent)
    {
        State.PreselectedId = intent?.PreselectedId;
        return ValueTask.CompletedTask;
    }

    private async Task ChooseAsync(Contact c)
    {
        // Resolve the inbound intent, then pop. The engine completes the awaiter on leave.
        if (Props is ContactPickerIntent awaitable) awaitable.SetResult(c);
        await _navigation.GoToAsync(Navigation.Relative().Pop());
    }

    private async Task CancelAsync()
    {
        // Leaving without SetResult → caller gets default(Contact)
        await _navigation.GoToAsync(Navigation.Relative().Pop());
    }
}
```

### API summary (`AwaitableIntent<T>`)

| Member (public)                | Effect                                                             |
|--------------------------------|--------------------------------------------------------------------|
| `SetResult(T result)`          | Stores the result; the awaiter completes when the page leaves.     |
| `SetException(Exception)`      | Faults the awaiter; caller's `await` rethrows.                     |
| `GetAwaiter()`                 | Makes the intent awaitable (`TaskAwaiter<T>`).                     |

The internal `IAwaitableIntentController.Complete()` is invoked by the **engine** when the page
leaves the stack — you don't call it yourself.

## Common mistakes

- ❌ Calling `SetResult` but **not** popping the page — the awaiter only completes on leave.
- ❌ Using a plain POCO where the caller needs a return value — only `AwaitableIntent<T>` is awaitable.
- ❌ Throwing from inside `OnAppearingAsync` to "cancel" — use `SetException` on the intent instead,
  or return `false` from an `ILeavingGuard` to cancel the navigation itself.
- ❌ Awaiting the intent on the **same** page that will resolve it — that deadlocks.

## Checklist

- [ ] Intent type matches the target page's generic hook argument.
- [ ] For result-returning flows: intent derives from `AwaitableIntent<T>`.
- [ ] Caller uses `ResolveIntentAsync<TPage, TResult>` (don't hand-roll the push+await).
- [ ] Picker page calls `SetResult`/`SetException` **and** pops.
- [ ] Caller handles the `default` result for the "user backed out" case.
